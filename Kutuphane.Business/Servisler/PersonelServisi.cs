using Kutuphane.DataAccess;
using Kutuphane.Entities;

namespace Kutuphane.Business;

/// <summary>Personel (kullanıcı hesabı) yönetimi. Yalnızca yönetici kullanabilir.</summary>
public class PersonelServisi : KayitServisi<Personel>
{
    protected override IQueryable<Personel> ListeSorgusu(IQueryable<Personel> sorgu) =>
        sorgu.Where(p => p.AktifMi).OrderBy(p => p.Ad).ThenBy(p => p.Soyad);

    /// <summary>Personelin şifresini hash'leyerek atar (en az 6 karakter).</summary>
    public void SifreBelirle(Personel personel, string sifre) =>
        personel.SifreHash = SifreGuvenligi.Hashle(sifre);

    protected override void Dogrula(Personel personel, KutuphaneDbContext db)
    {
        YoneticiOlmali();

        string kullaniciAdi = (personel.KullaniciAdi ?? string.Empty).Trim();
        if (kullaniciAdi.Length < 3 || kullaniciAdi.Contains(' '))
            throw new IsKuraliException("Kullanıcı adı en az 3 karakter olmalı ve boşluk içermemelidir.");
        personel.KullaniciAdi = kullaniciAdi;

        if (db.Personeller.Any(p => p.KullaniciAdi == kullaniciAdi && p.Id != personel.Id))
            throw new IsKuraliException($"'{kullaniciAdi}' kullanıcı adı başka bir personel tarafından kullanılıyor.");

        if (personel.Id == 0 && string.IsNullOrEmpty(personel.SifreHash))
            throw new IsKuraliException("Yeni personel için şifre belirlenmelidir.");

        // Son yönetici görevliye çevrilemez
        bool yoneticiydi = db.Personeller.Any(p => p.Id == personel.Id && p.Rol == PersonelRol.Yonetici);
        if (yoneticiydi && personel.Rol != PersonelRol.Yonetici && AktifYoneticiSayisi(db) <= 1)
            throw new IsKuraliException("Sistemde en az bir yönetici kalmalıdır; son yöneticinin rolü değiştirilemez.");
    }

    protected override void SilmeyiKontrolEt(Personel personel, KutuphaneDbContext db)
    {
        YoneticiOlmali();

        if (Oturum.AktifPersonel?.Id == personel.Id)
            throw new IsKuraliException("Kendi hesabınızı silemezsiniz.");

        if (personel.Rol == PersonelRol.Yonetici && AktifYoneticiSayisi(db) <= 1)
            throw new IsKuraliException("Sistemde en az bir yönetici kalmalıdır; son yönetici silinemez.");
    }

    private static int AktifYoneticiSayisi(KutuphaneDbContext db) =>
        db.Personeller.Count(p => p.Rol == PersonelRol.Yonetici && p.AktifMi);

    private static void YoneticiOlmali()
    {
        if (!Oturum.YoneticiMi)
            throw new IsKuraliException("Bu işlemi yalnızca yönetici yapabilir.");
    }
}