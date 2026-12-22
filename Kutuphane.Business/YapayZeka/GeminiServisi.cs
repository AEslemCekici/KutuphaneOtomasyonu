using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Nodes;

namespace Kutuphane.Business;

/// <summary>IYapayZekaServisi arayüzünün Google Gemini ile gerçekleştirimi.</summary>
public class GeminiServisi : IYapayZekaServisi
{
    // HttpClient tek bir kez oluşturulup tekrar kullanılır (önerilen kullanım).
    private static readonly HttpClient Istemci = new() { Timeout = TimeSpan.FromSeconds(60) };

    /// <summary>Geçici hatalarda (sunucu meşgul, kısa süreli kota) en fazla deneme sayısı.</summary>
    private const int EnFazlaDeneme = 3;

    private YapayZekaAyarlari? _ayarlar;

    public async Task<string> JsonCevapAlAsync(string istem, CancellationToken iptal = default)
    {
        _ayarlar ??= YapayZekaAyarlari.Oku();

        string adres = $"https://generativelanguage.googleapis.com/v1beta/models/{_ayarlar.Model}:generateContent";
        var govde = new
        {
            contents = new[] { new { parts = new[] { new { text = istem } } } },
            generationConfig = new { responseMimeType = "application/json", temperature = 0.3 }
        };

        for (int deneme = 1; ; deneme++)
        {
            using HttpResponseMessage cevap = await GonderAsync(adres, govde, iptal);
            string icerik = await cevap.Content.ReadAsStringAsync(iptal);

            if (cevap.IsSuccessStatusCode)
                return MetniCikar(icerik);

            // Sunucu meşgulse veya kısa süreli kota dolduysa beklemek işe yarar; diğer hatalarda yaramaz.
            bool geciciHata = cevap.StatusCode == HttpStatusCode.TooManyRequests || (int)cevap.StatusCode >= 500;
            if (!geciciHata || deneme == EnFazlaDeneme)
                throw new IsKuraliException(HataMesaji(cevap.StatusCode), new HttpRequestException(icerik));

            // Yeniden denemeden önce bekle: 2 sn, sonra 4 sn
            await Task.Delay(TimeSpan.FromSeconds(2 * deneme), iptal);
        }
    }

    /// <summary>İsteği gönderir; bağlantı ve zaman aşımı hatalarını anlaşılır hale getirir.</summary>
    private async Task<HttpResponseMessage> GonderAsync(string adres, object govde, CancellationToken iptal)
    {
        using var istek = new HttpRequestMessage(HttpMethod.Post, adres) { Content = JsonContent.Create(govde) };
        istek.Headers.Add("x-goog-api-key", _ayarlar!.ApiAnahtari);

        try
        {
            return await Istemci.SendAsync(istek, iptal);
        }
        catch (HttpRequestException ex)
        {
            throw new IsKuraliException("Yapay zeka servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new IsKuraliException("Yapay zeka servisi zamanında cevap vermedi. Lütfen tekrar deneyin.", ex);
        }
    }

    /// <summary>Gemini cevabının içinden modelin yazdığı metni çıkarır.</summary>
    private static string MetniCikar(string json)
    {
        JsonArray? parcalar = JsonNode.Parse(json)?["candidates"]?[0]?["content"]?["parts"]?.AsArray();
        var metin = new StringBuilder();

        if (parcalar is not null)
        {
            foreach (JsonNode? parca in parcalar)
            {
                bool dusunceMi = parca?["thought"]?.GetValue<bool>() == true;
                string? yazi = parca?["text"]?.GetValue<string>();
                if (!dusunceMi && yazi is not null)
                    metin.Append(yazi);
            }
        }

        if (metin.Length == 0)
            throw new IsKuraliException("Yapay zeka boş bir cevap döndürdü. Lütfen tekrar deneyin.");

        return metin.ToString();
    }

    private static string HataMesaji(HttpStatusCode kod) => (int)kod switch
    {
        400 => "Yapay zeka isteği geçersiz. API anahtarını ve model adını kontrol edin.",
        401 or 403 => "Gemini API anahtarı geçersiz veya yetkisiz.",
        404 => "Yapay zeka modeli bulunamadı. appsettings.json içindeki model adını kontrol edin.",
        429 => "Yapay zeka kullanım kotası doldu. Biraz bekleyip tekrar deneyin.",
        >= 500 => "Yapay zeka servisi şu anda yanıt vermiyor. Birkaç kez denendi; lütfen biraz sonra tekrar deneyin.",
        _ => $"Yapay zeka servisi beklenmeyen bir hata döndürdü ({(int)kod})."
    };
}