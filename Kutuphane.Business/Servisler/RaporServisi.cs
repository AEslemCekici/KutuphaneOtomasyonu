using Kutuphane.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Business;

/// <summary>Ana sayfa ve raporlar için özet bilgiler.</summary>
public class RaporServisi : ServisTabani
{
    // ======================= Ana sayfa =======================

    public GostergeOzeti Ozet() =>
        Calistir(db => new GostergeOzeti(
            db.Kitaplar.Count(k => k.AktifMi),
            db.KitapKopyalari.Count(k => k.Durum != KopyaDurumu.Kayip && k.Kitap.AktifMi),
            db.KitapKopyalari.Count(k => k.Durum == KopyaDurumu.Oduncte),
            db.OduncIslemleri.Count(o => o.IadeTarihi == null && o.SonIadeTarihi < DateTime.Today),
            db.Uyeler.Count(u => u.AktifMi),
            db.Rezervasyonlar.Count(r => r.Durum == RezervasyonDurumu.Bekliyor || r.Durum == RezervasyonDurumu.Ayrildi),
            db.Cezalar.Where(c => !c.OdendiMi).Sum(c => (decimal?)c.Tutar) ?? 0m));

    public List<GrafikVerisi> KategoriDagilimi() =>
        Calistir(db => db.Kitaplar
            .Where(k => k.AktifMi)
            .GroupBy(k => k.Kategori.Ad)
            .Select(g => new { Kategori = g.Key, Sayi = g.Count() })
            .OrderByDescending(x => x.Sayi)
            .AsEnumerable()
            .Select(x => new GrafikVerisi(x.Kategori, x.Sayi))
            .ToList());

    public List<GrafikVerisi> EnCokOkunanlar(int adet = 5) =>
        Calistir(db => db.OduncIslemleri
            .GroupBy(o => o.KitapKopyasi.Kitap.Ad)
            .Select(g => new { Kitap = g.Key, Sayi = g.Count() })
            .OrderByDescending(x => x.Sayi)
            .Take(adet)
            .AsEnumerable()
            .Select(x => new GrafikVerisi(x.Kitap, x.Sayi))
            .ToList());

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

    // ======================= Raporlar =======================
    // Tarih aralıkları gün bazındadır; bitiş günü de dahildir.

    public List<OduncGecmisiSatiri> OduncGecmisi(DateTime baslangic, DateTime bitis)
    {
        DateTime ilk = baslangic.Date, son = bitis.Date.AddDays(1);

        return Calistir(db => db.OduncIslemleri
            .Include(o => o.KitapKopyasi).ThenInclude(k => k.Kitap)
            .Include(o => o.Uye)
            .Include(o => o.VerenPersonel)
            .Where(o => o.VerilisTarihi >= ilk && o.VerilisTarihi < son)
            .OrderByDescending(o => o.VerilisTarihi)
            .AsEnumerable()
            .Select(o => new OduncGecmisiSatiri(
                o.KitapKopyasi.Barkod,
                o.KitapKopyasi.Kitap.Ad,
                o.Uye.UyeNo,
                o.Uye.AdSoyad,
                o.VerilisTarihi,
                o.SonIadeTarihi,
                o.IadeTarihi,
                o.VerenPersonel.AdSoyad,
                o.IadeEdildiMi ? "İade edildi" : o.GeciktiMi(DateTime.Now) ? "Gecikmede" : "Ödünçte"))
            .ToList());
    }

    public List<KitapIstatistigi> KitapOkunmaSayilari(DateTime baslangic, DateTime bitis)
    {
        DateTime ilk = baslangic.Date, son = bitis.Date.AddDays(1);

        return Calistir(db =>
        {
            Dictionary<int, int> sayilar = db.OduncIslemleri
                .Where(o => o.VerilisTarihi >= ilk && o.VerilisTarihi < son)
                .GroupBy(o => o.KitapKopyasi.KitapId)
                .Select(g => new { KitapId = g.Key, Sayi = g.Count() })
                .ToDictionary(x => x.KitapId, x => x.Sayi);

            List<int> kitapIdleri = sayilar.Keys.ToList();

            return db.Kitaplar
                .Include(k => k.Yazarlar)
                .Include(k => k.Kategori)
                .Where(k => kitapIdleri.Contains(k.Id))
                .AsEnumerable()
                .Select(k => new KitapIstatistigi(k.Ad, k.YazarlarMetni, k.Kategori.Ad, sayilar[k.Id]))
                .OrderByDescending(s => s.OduncSayisi)
                .ToList();
        });
    }

    public List<UyeIstatistigi> UyeIstatistikleri(DateTime baslangic, DateTime bitis)
    {
        DateTime ilk = baslangic.Date, son = bitis.Date.AddDays(1);

        return Calistir(db => db.OduncIslemleri
            .Include(o => o.Uye)
            .Where(o => o.VerilisTarihi >= ilk && o.VerilisTarihi < son)
            .AsEnumerable()
            .GroupBy(o => o.Uye)
            .Select(g => new UyeIstatistigi(
                g.Key.UyeNo,
                g.Key.AdSoyad,
                g.Key.UyeTipiAdi,
                g.Count(),
                g.Count(o => o.GecikmeGunu(DateTime.Now) > 0)))
            .OrderByDescending(s => s.OduncSayisi)
            .ToList());
    }

    public List<CezaSatiri> CezaRaporu(DateTime baslangic, DateTime bitis)
    {
        DateTime ilk = baslangic.Date, son = bitis.Date.AddDays(1);

        // Ceza listesini yeniden yazmak yerine ceza servisini kullanır.
        return new CezaServisi()
            .Listele(sadeceOdenmemisler: false)
            .Where(c => c.Tarih >= ilk && c.Tarih < son)
            .ToList();
    }
}