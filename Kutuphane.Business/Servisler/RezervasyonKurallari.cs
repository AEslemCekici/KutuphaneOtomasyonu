using Kutuphane.DataAccess;
using Kutuphane.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Business;

/// <summary>
/// Rezervasyon sırası kuralları. Ödünç ve rezervasyon servisleri ortak kullanır.
/// </summary>
internal static class RezervasyonKurallari
{
    /// <summary>Kitap için sırada bekleyen biri var mı?</summary>
    public static bool BekleyenVarMi(KutuphaneDbContext db, int kitapId) =>
        db.Rezervasyonlar.Any(r => r.KitapId == kitapId && r.Durum == RezervasyonDurumu.Bekliyor);

    /// <summary>
    /// İade edilen kopyayı sıradaki üyeye ayırır; sırada kimse yoksa rafa koyar.
    /// Ayrılan rezervasyonu döndürür (yoksa null).
    /// </summary>
    public static Rezervasyon? SiradakineAyir(KutuphaneDbContext db, KitapKopyasi kopya, Ayar ayar)
    {
        Rezervasyon? siradaki = db.Rezervasyonlar
            .Include(r => r.Uye)
            .Where(r => r.KitapId == kopya.KitapId && r.Durum == RezervasyonDurumu.Bekliyor)
            .OrderBy(r => r.KayitTarihi)
            .ThenBy(r => r.Id)
            .FirstOrDefault();

        if (siradaki is null)
        {
            kopya.Durum = KopyaDurumu.Rafta;
            return null;
        }

        siradaki.Durum = RezervasyonDurumu.Ayrildi;
        siradaki.AyrilanKopyaId = kopya.Id;
        siradaki.AyrilmaBitisTarihi = DateTime.Today.AddDays(ayar.RezervasyonBeklemeGun);
        kopya.Durum = KopyaDurumu.Ayrildi;
        return siradaki;
    }

    /// <summary>
    /// Ayrılma süresi dolan rezervasyonları kapatır ve kopyayı sıradakine
    /// (yoksa rafa) aktarır.
    /// </summary>
    public static void SuresiDolanlariIsle(KutuphaneDbContext db, Ayar ayar)
    {
        List<Rezervasyon> dolanlar = db.Rezervasyonlar
            .Include(r => r.AyrilanKopya)
            .Where(r => r.Durum == RezervasyonDurumu.Ayrildi && r.AyrilmaBitisTarihi < DateTime.Today)
            .ToList();

        foreach (Rezervasyon rezervasyon in dolanlar)
        {
            rezervasyon.Durum = RezervasyonDurumu.SuresiDoldu;
            if (rezervasyon.AyrilanKopya is { Durum: KopyaDurumu.Ayrildi } kopya)
                SiradakineAyir(db, kopya, ayar);

            db.SaveChanges();
        }
    }
}