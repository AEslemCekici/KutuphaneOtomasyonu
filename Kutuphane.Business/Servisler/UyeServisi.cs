using Kutuphane.DataAccess;
using Kutuphane.Entities;

namespace Kutuphane.Business;

public class UyeServisi : KayitServisi<Uye>
{
    private const string UyeNoOnEki = "U-";

    protected override IQueryable<Uye> ListeSorgusu(IQueryable<Uye> sorgu) =>
        sorgu.Where(u => u.AktifMi).OrderBy(u => u.Ad).ThenBy(u => u.Soyad);

    /// <summary>Yeni üyeye otomatik üye numarası verip kaydeder.</summary>
    public override void Kaydet(Uye uye)
    {
        if (uye.Id == 0 && string.IsNullOrWhiteSpace(uye.UyeNo))
            uye.UyeNo = Calistir(db => YeniUyeNo(db));

        base.Kaydet(uye);
    }

    protected override void Dogrula(Uye uye, KutuphaneDbContext db)
    {
        switch (uye)
        {
            case OgrenciUye ogrenci:
                if (string.IsNullOrWhiteSpace(ogrenci.OgrenciNo))
                    throw new IsKuraliException("Öğrenci numarası boş bırakılamaz.");
                if (string.IsNullOrWhiteSpace(ogrenci.Bolum))
                    throw new IsKuraliException("Bölüm boş bırakılamaz.");
                if (db.Uyeler.OfType<OgrenciUye>().Any(o => o.OgrenciNo == ogrenci.OgrenciNo && o.Id != ogrenci.Id))
                    throw new IsKuraliException($"{ogrenci.OgrenciNo} numaralı öğrenci zaten kayıtlı.");
                break;

            case AkademisyenUye akademisyen:
                if (string.IsNullOrWhiteSpace(akademisyen.Unvan))
                    throw new IsKuraliException("Unvan boş bırakılamaz.");
                if (string.IsNullOrWhiteSpace(akademisyen.Bolum))
                    throw new IsKuraliException("Bölüm boş bırakılamaz.");
                break;

            case DisUye disUye:
                if (string.IsNullOrWhiteSpace(disUye.Adres))
                    throw new IsKuraliException("Dış üyeler için adres boş bırakılamaz.");
                break;
        }
    }

    protected override void SilmeyiKontrolEt(Uye uye, KutuphaneDbContext db)
    {
        if (db.OduncIslemleri.Any(o => o.UyeId == uye.Id && o.IadeTarihi == null))
            throw new IsKuraliException("Üyenin iade etmediği kitaplar var; üyelik kapatılamaz.");

        if (db.Cezalar.Any(c => c.UyeId == uye.Id && !c.OdendiMi))
            throw new IsKuraliException("Üyenin ödenmemiş cezası var; üyelik kapatılamaz.");
    }

    /// <summary>Son üye numarasının bir fazlasını üretir (ör. U-00004 → U-00005).</summary>
    private static string YeniUyeNo(KutuphaneDbContext db)
    {
        int sonNumara = db.Uyeler
            .Select(u => u.UyeNo)
            .Where(n => n.StartsWith(UyeNoOnEki))
            .AsEnumerable()
            .Select(n => int.TryParse(n.Substring(UyeNoOnEki.Length), out int sayi) ? sayi : 0)
            .DefaultIfEmpty(0)
            .Max();

        return $"{UyeNoOnEki}{sonNumara + 1:D5}";
    }
}