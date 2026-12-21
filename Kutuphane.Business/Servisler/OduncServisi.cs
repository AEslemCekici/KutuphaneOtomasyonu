using Kutuphane.DataAccess;
using Kutuphane.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kutuphane.Business;

/// <summary>Ödünç verme, iade alma ve süre uzatma işlemleri.</summary>
public class OduncServisi : ServisTabani
{
    // ======================= Sorgular =======================

    public List<Uye> AktifUyeler() =>
        Calistir(db => db.Uyeler
            .Where(u => u.AktifMi)
            .OrderBy(u => u.Ad).ThenBy(u => u.Soyad)
            .ToList());

    /// <summary>Üyenin aktif ödünçlerini, cezasını ve kitap alıp alamayacağını getirir.</summary>
    public UyeOduncDurumu UyeDurumu(int uyeId) =>
        Calistir(db =>
        {
            Uye uye = db.Uyeler.Find(uyeId) ?? throw new IsKuraliException("Üye bulunamadı.");
            List<OduncSatiri> aktifler = UyeninAktifOduncleri(db, uyeId);
            decimal ceza = OdenmemisCeza(db, uyeId);
            return new UyeOduncDurumu(uye, aktifler, ceza, EngelNedeni(uye, aktifler, ceza));
        });

    /// <summary>Henüz iade edilmemiş tüm ödünçler (iade ekranı için).</summary>
    public List<OduncSatiri> AktifOduncler() =>
        Calistir(db => SatirlaraDonustur(db.OduncIslemleri.Where(o => o.IadeTarihi == null)));

    // ======================= Ödünç verme =======================

    public OduncIslemi OduncVer(int uyeId, string barkod)
    {
        int personelId = AktifPersonelId();

        return Calistir(db =>
        {
            Ayar ayar = db.Ayarlar.First();
            RezervasyonKurallari.SuresiDolanlariIsle(db, ayar);

            // 1) Üye kitap alabilir mi?
            Uye uye = db.Uyeler.Find(uyeId) ?? throw new IsKuraliException("Üye bulunamadı.");
            List<OduncSatiri> aktifler = UyeninAktifOduncleri(db, uyeId);
            string? engel = EngelNedeni(uye, aktifler, OdenmemisCeza(db, uyeId));
            if (engel is not null)
                throw new IsKuraliException(engel);

            // 2) Kopya verilebilir mi?
            KitapKopyasi kopya = KopyayiBul(db, barkod);
            if (!kopya.Kitap.AktifMi)
                throw new IsKuraliException("Bu kitap kütüphane kayıtlarından çıkarılmış.");

            bool ayniKitapUyede = db.OduncIslemleri.Any(o =>
                o.UyeId == uyeId && o.IadeTarihi == null && o.KitapKopyasi.KitapId == kopya.KitapId);
            if (ayniKitapUyede)
                throw new IsKuraliException($"'{kopya.Kitap.Ad}' kitabının bir kopyası zaten bu üyede.");

            switch (kopya.Durum)
            {
                case KopyaDurumu.Rafta:
                    break;

                case KopyaDurumu.Ayrildi:
                    Rezervasyon? ayrilan = db.Rezervasyonlar
                        .Include(r => r.Uye)
                        .FirstOrDefault(r => r.AyrilanKopyaId == kopya.Id && r.Durum == RezervasyonDurumu.Ayrildi);
                    if (ayrilan is not null && ayrilan.UyeId != uyeId)
                        throw new IsKuraliException(
                            $"Bu kopya {ayrilan.Uye.AdSoyad} için {ayrilan.AyrilmaBitisTarihi:dd.MM.yyyy} tarihine kadar ayrılmış.");
                    break;

                case KopyaDurumu.Oduncte:
                    throw new IsKuraliException("Bu kopya zaten ödünçte.");

                default:
                    string durum = kopya.Durum == KopyaDurumu.Kayip ? "kayıp" : "hasarlı";
                    throw new IsKuraliException($"Bu kopya {durum} olarak işaretli; ödünç verilemez.");
            }

            // 3) Üyenin bu kitap için rezervasyonu varsa tamamlandı say
            List<Rezervasyon> uyeninRezervasyonlari = db.Rezervasyonlar
                .Where(r => r.UyeId == uyeId && r.KitapId == kopya.KitapId &&
                            (r.Durum == RezervasyonDurumu.Bekliyor || r.Durum == RezervasyonDurumu.Ayrildi))
                .ToList();
            foreach (Rezervasyon rezervasyon in uyeninRezervasyonlari)
                rezervasyon.Durum = RezervasyonDurumu.Tamamlandi;

            // 4) Ödünç kaydı (süre üye tipine göre: çok biçimlilik)
            kopya.Durum = KopyaDurumu.Oduncte;
            var odunc = new OduncIslemi
            {
                KitapKopyasiId = kopya.Id,
                UyeId = uyeId,
                VerenPersonelId = personelId,
                VerilisTarihi = DateTime.Now,
                SonIadeTarihi = DateTime.Today.AddDays(uye.OduncSuresiGun)
            };
            db.OduncIslemleri.Add(odunc);

            db.SaveChanges();
            return odunc;
        });
    }

    // ======================= İade =======================

    public IadeSonucu IadeAl(string barkod, IadeTuru tur = IadeTuru.Normal)
    {
        int personelId = AktifPersonelId();

        return Calistir(db =>
        {
            Ayar ayar = db.Ayarlar.First();
            KitapKopyasi kopya = KopyayiBul(db, barkod);

            OduncIslemi odunc = db.OduncIslemleri
                .Include(o => o.Uye)
                .FirstOrDefault(o => o.KitapKopyasiId == kopya.Id && o.IadeTarihi == null)
                ?? throw new IsKuraliException("Bu kopya şu anda ödünçte görünmüyor.");

            odunc.IadeTarihi = DateTime.Now;
            odunc.IadeAlanPersonelId = personelId;

            // Gecikme cezası
            decimal toplamCeza = 0;
            int gecikme = odunc.GecikmeGunu(DateTime.Now);
            if (gecikme > 0)
                toplamCeza += CezaEkle(db, odunc, CezaTuru.Gecikme, gecikme * ayar.GunlukGecikmeCezasi, $"{gecikme} gün gecikme");

            // Kopyanın yeni durumu
            string? rezervasyonBilgisi = null;
            switch (tur)
            {
                case IadeTuru.Kayip:
                    kopya.Durum = KopyaDurumu.Kayip;
                    toplamCeza += CezaEkle(db, odunc, CezaTuru.Kayip, kopya.Kitap.Bedel, "Kayıp kitap bedeli");
                    break;

                case IadeTuru.Hasarli:
                    kopya.Durum = KopyaDurumu.Hasarli;
                    toplamCeza += CezaEkle(db, odunc, CezaTuru.Hasar, kopya.Kitap.Bedel, "Hasarlı kitap bedeli");
                    break;

                default:
                    Rezervasyon? ayrilan = RezervasyonKurallari.SiradakineAyir(db, kopya, ayar);
                    if (ayrilan is not null)
                        rezervasyonBilgisi =
                            $"Bu kitap rezervasyon sırasındaki {ayrilan.Uye.AdSoyad} ({ayrilan.Uye.Telefon}) için " +
                            $"{ayrilan.AyrilmaBitisTarihi:dd.MM.yyyy} tarihine kadar ayrıldı. Lütfen rafa koymayın.";
                    break;
            }

            db.SaveChanges();
            return new IadeSonucu(kopya.Kitap.Ad, odunc.Uye.AdSoyad, gecikme, toplamCeza, rezervasyonBilgisi);
        });
    }

    // ======================= Süre uzatma =======================

    /// <summary>Süreyi uzatır; yeni tarihi ve bekleyen olduğu için kısaltılıp kısaltılmadığını döndürür.</summary>
    public (DateTime YeniTarih, bool BekleyenVardi) SureUzat(int oduncId)
    {
        return Calistir(db =>
        {
            Ayar ayar = db.Ayarlar.First();
            OduncIslemi odunc = db.OduncIslemleri
                .Include(o => o.Uye)
                .Include(o => o.KitapKopyasi)
                .FirstOrDefault(o => o.Id == oduncId)
                ?? throw new IsKuraliException("Ödünç kaydı bulunamadı.");

            if (odunc.IadeEdildiMi)
                throw new IsKuraliException("Bu kitap zaten iade edilmiş.");
            if (odunc.GeciktiMi(DateTime.Now))
                throw new IsKuraliException("İade süresi geçmiş kitabın süresi uzatılamaz. Önce iade alınmalıdır.");
            if (odunc.UzatmaSayisi >= odunc.Uye.UzatmaHakki)
                throw new IsKuraliException(
                    $"Uzatma hakkı doldu ({odunc.Uye.UyeTipiAdi} üyeler en fazla {odunc.Uye.UzatmaHakki} kez uzatabilir).");

            // Kitabı bekleyen varsa kısa uzatma (ayarlardaki gün), yoksa üyenin normal süresi
            bool bekleyenVar = RezervasyonKurallari.BekleyenVarMi(db, odunc.KitapKopyasi.KitapId);
            int ekGun = bekleyenVar ? ayar.BekleyenVarkenUzatmaGun : odunc.Uye.OduncSuresiGun;

            odunc.SonIadeTarihi = odunc.SonIadeTarihi.AddDays(ekGun);
            odunc.UzatmaSayisi++;
            db.SaveChanges();

            return (odunc.SonIadeTarihi, bekleyenVar);
        });
    }

    // ======================= Yardımcılar =======================

    /// <summary>Üyenin kitap almasına engel bir durum varsa nedenini döndürür.</summary>
    private static string? EngelNedeni(Uye uye, List<OduncSatiri> aktifler, decimal odenmemisCeza)
    {
        if (!uye.AktifMi)
            return "Üyelik kapatılmış.";
        if (odenmemisCeza > 0)
            return $"Üyenin ödenmemiş {odenmemisCeza:N2} TL cezası var.";
        if (aktifler.Any(o => o.GeciktiMi))
            return "Üyenin iade süresi geçmiş kitabı var.";
        if (aktifler.Count >= uye.OduncLimiti)
            return $"Üye ödünç limitine ulaştı ({uye.UyeTipiAdi}: en fazla {uye.OduncLimiti} kitap).";
        return null;
    }

    private static List<OduncSatiri> UyeninAktifOduncleri(KutuphaneDbContext db, int uyeId) =>
        SatirlaraDonustur(db.OduncIslemleri.Where(o => o.UyeId == uyeId && o.IadeTarihi == null));

    private static decimal OdenmemisCeza(KutuphaneDbContext db, int uyeId) =>
        db.Cezalar.Where(c => c.UyeId == uyeId && !c.OdendiMi).Sum(c => (decimal?)c.Tutar) ?? 0m;

    private static List<OduncSatiri> SatirlaraDonustur(IQueryable<OduncIslemi> sorgu) =>
        sorgu.Include(o => o.KitapKopyasi).ThenInclude(k => k.Kitap)
             .Include(o => o.Uye)
             .OrderBy(o => o.SonIadeTarihi)
             .AsEnumerable()
             .Select(o => new OduncSatiri(
                 o.Id,
                 o.KitapKopyasi.Barkod,
                 o.KitapKopyasi.Kitap.Ad,
                 o.Uye.UyeNo,
                 o.Uye.AdSoyad,
                 o.VerilisTarihi,
                 o.SonIadeTarihi,
                 o.UzatmaSayisi,
                 o.GecikmeGunu(DateTime.Now)))
             .ToList();

    private static KitapKopyasi KopyayiBul(KutuphaneDbContext db, string barkod)
    {
        string aranan = (barkod ?? string.Empty).Trim().ToUpperInvariant();
        if (aranan.Length == 0)
            throw new IsKuraliException("Lütfen bir barkod girin.");

        return db.KitapKopyalari.Include(k => k.Kitap).FirstOrDefault(k => k.Barkod == aranan)
            ?? throw new IsKuraliException($"{aranan} barkodlu kopya bulunamadı.");
    }

    private static decimal CezaEkle(KutuphaneDbContext db, OduncIslemi odunc, CezaTuru tur, decimal tutar, string aciklama)
    {
        if (tutar <= 0)
            return 0;

        db.Cezalar.Add(new Ceza
        {
            UyeId = odunc.UyeId,
            OduncIslemi = odunc,
            Tur = tur,
            Tutar = tutar,
            Aciklama = aciklama
        });
        return tutar;
    }

    private static int AktifPersonelId() =>
        Oturum.AktifPersonel?.Id ?? throw new IsKuraliException("Oturum açık değil. Lütfen yeniden giriş yapın.");
}