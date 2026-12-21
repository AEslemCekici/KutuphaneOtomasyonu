using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Unicode;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Business;

/// <summary>
/// Yapay zeka destekli kitap önerisi ve doğal dille arama.
/// Yapay zekaya yalnızca kitap bilgileri gönderilir; üyenin kişisel bilgileri gönderilmez.
/// </summary>
public class KitapAsistani : ServisTabani
{
    private const int EnFazlaOneri = 3;

    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        // Türkçe karakterler kaçış koduna (\u00fc gibi) çevrilmeden yazılsın.
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    private readonly IYapayZekaServisi _yapayZeka;

    /// <summary>Varsayılan olarak Gemini kullanılır.</summary>
    public KitapAsistani() : this(new GeminiServisi())
    {
    }

    /// <summary>Farklı bir yapay zeka servisi dışarıdan verilebilir (bağımlılık enjeksiyonu).</summary>
    public KitapAsistani(IYapayZekaServisi yapayZeka)
    {
        _yapayZeka = yapayZeka;
    }

    /// <summary>Yapay zekaya gönderilen kitap bilgisi.</summary>
    private sealed record KatalogKitabi(
        int Id, string Ad, string Yazarlar, string YazarUlkeleri, string Kategori,
        string Dil, int SayfaSayisi, int BasimYili, int RaftakiKopya);

    // ======================= Kitap önerisi =======================

    public async Task<List<AsistanKitapSatiri>> OneriGetirAsync(int uyeId, CancellationToken iptal = default)
    {
        List<KatalogKitabi> katalog = await Task.Run(() => KatalogGetir(), iptal);
        HashSet<int> okunanIdler = await Task.Run(() => OkunanKitapIdleri(uyeId), iptal);

        List<KatalogKitabi> okunanlar = katalog.Where(k => okunanIdler.Contains(k.Id)).ToList();
        List<KatalogKitabi> adaylar = katalog.Where(k => !okunanIdler.Contains(k.Id)).ToList();
        if (adaylar.Count == 0)
            throw new IsKuraliException("Üyenin okumadığı kitap kalmadı; önerilecek kitap yok.");

        string okunanMetni = okunanlar.Count == 0
            ? "Üye henüz hiç kitap okumamış; farklı türlerden ilgi çekici kitaplar öner."
            : Json(okunanlar.Select(k => new { k.Ad, k.Yazarlar, k.Kategori }));

        string istem = $$"""
            Sen bir üniversite kütüphanesinde çalışan deneyimli bir kitap danışmanısın.

            Üyenin daha önce okuduğu kitaplar:
            {{okunanMetni}}

            Kütüphanedeki aday kitaplar (YALNIZCA bu listeden seçebilirsin):
            {{Json(adaylar)}}

            Görev: Üyenin zevkine en uygun en fazla {{EnFazlaOneri}} kitabı seç. Rafta kopyası olan kitaplara öncelik ver.
            Her öneri için kitabın neden uygun olduğunu anlatan, en fazla iki cümlelik Türkçe bir gerekçe yaz.
            Yalnızca şu JSON biçiminde cevap ver:
            {"oneriler":[{"kitapId":1,"neden":"..."}]}
            """;

        JsonNode kok = JsonCoz(await _yapayZeka.JsonCevapAlAsync(istem, iptal));
        Dictionary<int, KatalogKitabi> adayTablosu = adaylar.ToDictionary(k => k.Id);
        var oneriler = new List<AsistanKitapSatiri>();

        foreach (JsonNode? oneri in kok["oneriler"] as JsonArray ?? new JsonArray())
        {
            // Katalogda olmayan (uydurma) veya tekrar eden kitaplar elenir.
            if (!int.TryParse(oneri?["kitapId"]?.ToString(), out int kitapId) ||
                !adayTablosu.TryGetValue(kitapId, out KatalogKitabi? kitap) ||
                oneriler.Any(o => o.KitapId == kitapId))
                continue;

            oneriler.Add(Satir(kitap, oneri?["neden"]?.ToString() ?? string.Empty));
            if (oneriler.Count == EnFazlaOneri)
                break;
        }

        if (oneriler.Count == 0)
            throw new IsKuraliException("Yapay zeka uygun bir öneri üretemedi. Lütfen tekrar deneyin.");

        return oneriler;
    }

    // ======================= Doğal dille arama =======================

    public async Task<KitapAramaSonucu> AraAsync(string istek, CancellationToken iptal = default)
    {
        string sorgu = (istek ?? string.Empty).Trim();
        if (sorgu.Length < 3)
            throw new IsKuraliException("Lütfen ne aradığınızı birkaç kelimeyle yazın.");
        if (sorgu.Length > 300)
            throw new IsKuraliException("Arama isteği en fazla 300 karakter olabilir.");

        List<KatalogKitabi> katalog = await Task.Run(() => KatalogGetir(), iptal);

        string istem = $$"""
            Sen bir üniversite kütüphanesinin arama asistanısın.
            Kullanıcının isteği: "{{sorgu.Replace("\"", "'")}}"

            Kütüphanedeki kitaplar:
            {{Json(katalog)}}

            Görev: İsteğe uyan kitapları seç. Sayfa sayısı, basım yılı, dil, kategori ve yazar ülkesi gibi koşullara kesin olarak uy.
            İstek bir kitap araması değilse veya uyan kitap yoksa boş liste döndür.
            Yalnızca şu JSON biçiminde cevap ver:
            {"kitapIdleri":[1,2],"aciklama":"İsteği nasıl yorumladığını anlatan kısa bir Türkçe cümle"}
            """;

        JsonNode kok = JsonCoz(await _yapayZeka.JsonCevapAlAsync(istem, iptal));
        Dictionary<int, KatalogKitabi> katalogTablosu = katalog.ToDictionary(k => k.Id);

        List<AsistanKitapSatiri> bulunanlar = (kok["kitapIdleri"] as JsonArray ?? new JsonArray())
            .Select(n => int.TryParse(n?.ToString(), out int id) ? id : 0)
            .Where(katalogTablosu.ContainsKey)   // uydurma numaralar elenir
            .Distinct()
            .Select(id => Satir(katalogTablosu[id], string.Empty))
            .ToList();

        return new KitapAramaSonucu(bulunanlar, kok["aciklama"]?.ToString() ?? string.Empty);
    }

    // ======================= Yardımcılar =======================

    private List<KatalogKitabi> KatalogGetir() =>
        Calistir(db => db.Kitaplar
            .Where(k => k.AktifMi)
            .Include(k => k.Yazarlar)
            .Include(k => k.Kategori)
            .Include(k => k.Kopyalar)
            .AsSplitQuery()
            .AsEnumerable()
            .Select(k => new KatalogKitabi(
                k.Id,
                k.Ad,
                k.YazarlarMetni,
                string.Join(", ", k.Yazarlar.Select(y => y.Ulke).Where(u => !string.IsNullOrWhiteSpace(u)).Distinct()),
                k.Kategori.Ad,
                k.Dil,
                k.SayfaSayisi,
                k.BasimYili,
                k.RaftakiKopyaSayisi))
            .ToList());

    private HashSet<int> OkunanKitapIdleri(int uyeId) =>
        Calistir(db =>
        {
            if (!db.Uyeler.Any(u => u.Id == uyeId))
                throw new IsKuraliException("Üye bulunamadı.");

            return db.OduncIslemleri
                .Where(o => o.UyeId == uyeId)
                .Select(o => o.KitapKopyasi.KitapId)
                .Distinct()
                .ToHashSet();
        });

    private static string Json<T>(T veri) => JsonSerializer.Serialize(veri, JsonAyarlari);

    /// <summary>Yapay zeka cevabını JSON olarak çözer (varsa ``` işaretlerini temizler).</summary>
    private static JsonNode JsonCoz(string metin)
    {
        string temiz = metin.Trim();
        if (temiz.StartsWith("```"))
        {
            int ilkSatirSonu = temiz.IndexOf('\n');
            if (ilkSatirSonu >= 0)
                temiz = temiz[(ilkSatirSonu + 1)..];

            int kapanis = temiz.LastIndexOf("```", StringComparison.Ordinal);
            if (kapanis >= 0)
                temiz = temiz[..kapanis];
        }

        try
        {
            return JsonNode.Parse(temiz) ?? throw new JsonException("Boş cevap");
        }
        catch (JsonException ex)
        {
            throw new IsKuraliException("Yapay zekanın cevabı anlaşılamadı. Lütfen tekrar deneyin.", ex);
        }
    }

    private static AsistanKitapSatiri Satir(KatalogKitabi kitap, string not) =>
        new(kitap.Id, kitap.Ad, kitap.Yazarlar, kitap.Kategori, kitap.SayfaSayisi, kitap.BasimYili, kitap.RaftakiKopya, not);
}