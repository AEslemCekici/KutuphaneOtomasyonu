using Kutuphane.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Business;

/// <summary>Rezervasyon (sıraya girme) işlemleri.</summary>
public class RezervasyonServisi : ServisTabani
{
    /// <summary>Rezervasyonları listeler; bekleyenlerin sıra numarasını hesaplar.</summary>
    public List<RezervasyonSatiri> Listele(bool sadeceAktifler) =>
        Calistir(db =>
        {
            // Önce süresi dolan ayırmaları kapat
            RezervasyonKurallari.SuresiDolanlariIsle(db, db.Ayarlar.First());

            IQueryable<Rezervasyon> sorgu = db.Rezervasyonlar
                .Include(r => r.Kitap)
                .Include(r => r.Uye)
                .Include(r => r.AyrilanKopya);

            if (sadeceAktifler)
                sorgu = sorgu.Where(r => r.Durum == RezervasyonDurumu.Bekliyor || r.Durum == RezervasyonDurumu.Ayrildi);

            List<Rezervasyon> rezervasyonlar = sorgu.OrderBy(r => r.KayitTarihi).ThenBy(r => r.Id).ToList();

            // Her kitap için bekleyenlerin sıra numarası (rezervasyon Id → sıra)
            var siraNumaralari = new Dictionary<int, int>();
            foreach (var kitabinSirasi in rezervasyonlar
                         .Where(r => r.Durum == RezervasyonDurumu.Bekliyor)
                         .GroupBy(r => r.KitapId))
            {
                int sira = 1;
                foreach (Rezervasyon rezervasyon in kitabinSirasi)
                    siraNumaralari[rezervasyon.Id] = sira++;
            }

            return rezervasyonlar
                .OrderByDescending(r => r.KayitTarihi)
                .Select(r => new RezervasyonSatiri(
                    r.Id,
                    r.Kitap.Ad,
                    r.Uye.UyeNo,
                    r.Uye.AdSoyad,
                    r.Uye.Telefon,
                    r.Durum,
                    DurumAdi(r.Durum),
                    r.KayitTarihi,
                    siraNumaralari.TryGetValue(r.Id, out int siraNo) ? siraNo : null,
                    r.AyrilanKopya?.Barkod,
                    r.AyrilmaBitisTarihi))
                .ToList();
        });

    /// <summary>Üyeyi kitabın sırasına ekler ve sıra numarasını döndürür.</summary>
    public int RezervasyonYap(int uyeId, int kitapId) =>
        Calistir(db =>
        {
            Uye uye = db.Uyeler.Find(uyeId) ?? throw new IsKuraliException("Üye bulunamadı.");
            if (!uye.AktifMi)
                throw new IsKuraliException("Üyelik kapatılmış.");
            if (db.Cezalar.Any(c => c.UyeId == uyeId && !c.OdendiMi))
                throw new IsKuraliException("Ödenmemiş cezası olan üye rezervasyon yapamaz.");

            Kitap kitap = db.Kitaplar
                .Include(k => k.Kopyalar)
                .FirstOrDefault(k => k.Id == kitapId && k.AktifMi)
                ?? throw new IsKuraliException("Kitap bulunamadı.");

            if (kitap.Kopyalar.Any(k => k.Durum == KopyaDurumu.Rafta))
                throw new IsKuraliException($"'{kitap.Ad}' kitabının rafta kopyası var; rezervasyona gerek yok, doğrudan ödünç verilebilir.");
            if (!kitap.Kopyalar.Any(k => k.Durum is KopyaDurumu.Oduncte or KopyaDurumu.Ayrildi))
                throw new IsKuraliException("Bu kitabın kullanılabilir kopyası yok (kopyalar kayıp veya hasarlı).");

            if (db.OduncIslemleri.Any(o => o.UyeId == uyeId && o.IadeTarihi == null && o.KitapKopyasi.KitapId == kitapId))
                throw new IsKuraliException("Bu kitap zaten üyede.");

            bool zatenSirada = db.Rezervasyonlar.Any(r => r.UyeId == uyeId && r.KitapId == kitapId &&
                (r.Durum == RezervasyonDurumu.Bekliyor || r.Durum == RezervasyonDurumu.Ayrildi));
            if (zatenSirada)
                throw new IsKuraliException("Üyenin bu kitap için zaten aktif bir rezervasyonu var.");

            db.Rezervasyonlar.Add(new Rezervasyon { UyeId = uyeId, KitapId = kitapId });
            db.SaveChanges();

            return db.Rezervasyonlar.Count(r => r.KitapId == kitapId && r.Durum == RezervasyonDurumu.Bekliyor);
        });

    /// <summary>Rezervasyonu iptal eder; kitap ayrılmışsa sıradakine aktarılır.</summary>
    public void IptalEt(int rezervasyonId)
    {
        Calistir(db =>
        {
            Ayar ayar = db.Ayarlar.First();
            Rezervasyon rezervasyon = db.Rezervasyonlar
                .Include(r => r.AyrilanKopya)
                .FirstOrDefault(r => r.Id == rezervasyonId)
                ?? throw new IsKuraliException("Rezervasyon bulunamadı.");

            switch (rezervasyon.Durum)
            {
                case RezervasyonDurumu.Bekliyor:
                    rezervasyon.Durum = RezervasyonDurumu.IptalEdildi;
                    break;

                case RezervasyonDurumu.Ayrildi:
                    rezervasyon.Durum = RezervasyonDurumu.IptalEdildi;
                    if (rezervasyon.AyrilanKopya is { Durum: KopyaDurumu.Ayrildi } kopya)
                        RezervasyonKurallari.SiradakineAyir(db, kopya, ayar);
                    break;

                default:
                    throw new IsKuraliException("Bu rezervasyon zaten kapanmış.");
            }

            db.SaveChanges();
        });
    }

    private static string DurumAdi(RezervasyonDurumu durum) => durum switch
    {
        RezervasyonDurumu.Bekliyor => "Sırada bekliyor",
        RezervasyonDurumu.Ayrildi => "Kitap ayrıldı",
        RezervasyonDurumu.Tamamlandi => "Teslim edildi",
        RezervasyonDurumu.IptalEdildi => "İptal edildi",
        RezervasyonDurumu.SuresiDoldu => "Süresi doldu",
        _ => durum.ToString()
    };
}