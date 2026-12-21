using Kutuphane.Entities;

namespace Kutuphane.Business;

/// <summary>Sistem ayarlarını okur ve (yalnızca yönetici) günceller.</summary>
public class AyarServisi : ServisTabani
{
    public Ayar Getir() => Calistir(db => db.Ayarlar.First());

    public void Kaydet(decimal gunlukGecikmeCezasi, int rezervasyonBeklemeGun, int bekleyenVarkenUzatmaGun)
    {
        if (!Oturum.YoneticiMi)
            throw new IsKuraliException("Ayarları yalnızca yönetici değiştirebilir.");
        if (gunlukGecikmeCezasi < 0 || gunlukGecikmeCezasi > 1000)
            throw new IsKuraliException("Günlük gecikme cezası 0 ile 1000 TL arasında olmalıdır.");
        if (rezervasyonBeklemeGun < 1 || rezervasyonBeklemeGun > 30)
            throw new IsKuraliException("Rezervasyon bekleme süresi 1 ile 30 gün arasında olmalıdır.");
        if (bekleyenVarkenUzatmaGun < 1 || bekleyenVarkenUzatmaGun > 60)
            throw new IsKuraliException("Bekleyen varken uzatma süresi 1 ile 60 gün arasında olmalıdır.");

        Calistir(db =>
        {
            Ayar ayar = db.Ayarlar.First();
            ayar.GunlukGecikmeCezasi = gunlukGecikmeCezasi;
            ayar.RezervasyonBeklemeGun = rezervasyonBeklemeGun;
            ayar.BekleyenVarkenUzatmaGun = bekleyenVarkenUzatmaGun;
            db.SaveChanges();
        });
    }
}