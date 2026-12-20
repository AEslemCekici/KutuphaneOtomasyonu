using Kutuphane.Entities;

namespace Kutuphane.Business;

/// <summary>Kitapların barkodlu fiziksel kopyalarını yönetir.</summary>
public class KopyaServisi : ServisTabani
{
    private const string BarkodOnEki = "KTP-";

    public List<KitapKopyasi> KitabinKopyalari(int kitapId) =>
        Calistir(db => db.KitapKopyalari
            .Where(k => k.KitapId == kitapId)
            .OrderBy(k => k.Barkod)
            .ToList());

    /// <summary>Kitaba otomatik barkodlu yeni kopyalar ekler.</summary>
    public void KopyaEkle(int kitapId, int adet, string? rafKonumu)
    {
        if (adet < 1 || adet > 50)
            throw new IsKuraliException("Tek seferde 1 ile 50 arasında kopya eklenebilir.");

        Calistir(db =>
        {
            if (!db.Kitaplar.Any(k => k.Id == kitapId && k.AktifMi))
                throw new IsKuraliException("Kitap bulunamadı.");

            // Son barkod numarasını bul (ör. KTP-00024 → 24)
            int sonNumara = db.KitapKopyalari
                .Select(k => k.Barkod)
                .Where(b => b.StartsWith(BarkodOnEki))
                .AsEnumerable()
                .Select(b => int.TryParse(b.Substring(BarkodOnEki.Length), out int n) ? n : 0)
                .DefaultIfEmpty(0)
                .Max();

            for (int i = 1; i <= adet; i++)
            {
                db.KitapKopyalari.Add(new KitapKopyasi
                {
                    KitapId = kitapId,
                    Barkod = $"{BarkodOnEki}{sonNumara + i:D5}",
                    RafKonumu = string.IsNullOrWhiteSpace(rafKonumu) ? null : rafKonumu.Trim()
                });
            }

            db.SaveChanges();
        });
    }

    /// <summary>Kopyanın raf konumunu ve durumunu günceller.</summary>
    public void KopyaGuncelle(int kopyaId, string? rafKonumu, KopyaDurumu yeniDurum)
    {
        Calistir(db =>
        {
            KitapKopyasi kopya = db.KitapKopyalari.Find(kopyaId)
                ?? throw new IsKuraliException("Kopya bulunamadı.");

            if (kopya.Durum != yeniDurum)
            {
                bool suAnIslemde = kopya.Durum is KopyaDurumu.Oduncte or KopyaDurumu.Ayrildi;
                bool islemDurumunaGeciyor = yeniDurum is KopyaDurumu.Oduncte or KopyaDurumu.Ayrildi;
                if (suAnIslemde || islemDurumunaGeciyor)
                    throw new IsKuraliException(
                        "'Ödünçte' ve 'Ayrıldı' durumları yalnızca ödünç ve rezervasyon işlemleriyle değişir; elle değiştirilemez.");
            }

            kopya.RafKonumu = string.IsNullOrWhiteSpace(rafKonumu) ? null : rafKonumu.Trim();
            kopya.Durum = yeniDurum;
            db.SaveChanges();
        });
    }

    /// <summary>Hiç kullanılmamış kopyayı siler; geçmişi olan kopya silinemez.</summary>
    public void KopyaSil(int kopyaId)
    {
        Calistir(db =>
        {
            KitapKopyasi kopya = db.KitapKopyalari.Find(kopyaId)
                ?? throw new IsKuraliException("Kopya bulunamadı.");

            bool gecmisiVar = db.OduncIslemleri.Any(o => o.KitapKopyasiId == kopyaId)
                           || db.Rezervasyonlar.Any(r => r.AyrilanKopyaId == kopyaId);
            if (gecmisiVar)
                throw new IsKuraliException(
                    "Bu kopyanın ödünç geçmişi var; silinemez. Kullanım dışıysa durumunu 'Kayıp' veya 'Hasarlı' yapın.");

            db.KitapKopyalari.Remove(kopya);
            db.SaveChanges();
        });
    }
}