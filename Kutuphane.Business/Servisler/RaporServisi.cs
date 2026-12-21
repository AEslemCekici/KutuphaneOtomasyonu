using Kutuphane.Entities;

namespace Kutuphane.Business;

/// <summary>Ana sayfa ve raporlar için özet bilgiler.</summary>
public class RaporServisi : ServisTabani
{
    public GostergeOzeti Ozet() =>
        Calistir(db => new GostergeOzeti(
            db.Kitaplar.Count(k => k.AktifMi),
            db.KitapKopyalari.Count(k => k.Durum != KopyaDurumu.Kayip && k.Kitap.AktifMi),
            db.KitapKopyalari.Count(k => k.Durum == KopyaDurumu.Oduncte),
            db.OduncIslemleri.Count(o => o.IadeTarihi == null && o.SonIadeTarihi < DateTime.Today),
            db.Uyeler.Count(u => u.AktifMi),
            db.Rezervasyonlar.Count(r => r.Durum == RezervasyonDurumu.Bekliyor || r.Durum == RezervasyonDurumu.Ayrildi),
            db.Cezalar.Where(c => !c.OdendiMi).Sum(c => (decimal?)c.Tutar) ?? 0m));

    /// <summary>Her kategoride kaç kitap olduğu.</summary>
    public List<GrafikVerisi> KategoriDagilimi() =>
        Calistir(db => db.Kitaplar
            .Where(k => k.AktifMi)
            .GroupBy(k => k.Kategori.Ad)
            .Select(g => new { Kategori = g.Key, Sayi = g.Count() })
            .OrderByDescending(x => x.Sayi)
            .AsEnumerable()
            .Select(x => new GrafikVerisi(x.Kategori, x.Sayi))
            .ToList());

    /// <summary>En çok ödünç alınan kitaplar.</summary>
    public List<GrafikVerisi> EnCokOkunanlar(int adet = 5) =>
        Calistir(db => db.OduncIslemleri
            .GroupBy(o => o.KitapKopyasi.Kitap.Ad)
            .Select(g => new { Kitap = g.Key, Sayi = g.Count() })
            .OrderByDescending(x => x.Sayi)
            .Take(adet)
            .AsEnumerable()
            .Select(x => new GrafikVerisi(x.Kitap, x.Sayi))
            .ToList());

    /// <summary>Son günlerde her gün kaç ödünç verildiği (ödünç olmayan günler 0).</summary>
    public List<GrafikVerisi> GunlukOduncSayilari(int gunSayisi = 14) =>
        Calistir(db =>
        {
            DateTime baslangic = DateTime.Today.AddDays(-(gunSayisi - 1));

            Dictionary<DateTime, int> gunluk = db.OduncIslemleri
                .Where(o => o.VerilisTarihi >= baslangic)
                .GroupBy(o => o.VerilisTarihi.Date)
                .Select(g => new { Gun = g.Key, Sayi = g.Count() })
                .ToList()
                .ToDictionary(x => x.Gun, x => x.Sayi);

            return Enumerable.Range(0, gunSayisi)
                .Select(i => baslangic.AddDays(i))
                .Select(gun => new GrafikVerisi(gun.ToString("dd.MM"), gunluk.TryGetValue(gun, out int sayi) ? sayi : 0))
                .ToList();
        });
}