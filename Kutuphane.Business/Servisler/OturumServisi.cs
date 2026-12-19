using Kutuphane.DataAccess;
using Kutuphane.Entities;

namespace Kutuphane.Business;

public class OturumServisi : ServisTabani
{
    public Personel GirisYap(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            throw new IsKuraliException("Kullanıcı adı ve şifre boş bırakılamaz.");

        string arananAd = kullaniciAdi.Trim();

        Personel personel = Calistir(db =>
        {
            var repo = new Repository<Personel>(db);
            Personel? bulunan = repo.Bul(p => p.KullaniciAdi == arananAd).FirstOrDefault();

            // Güvenlik gereği hangi bilginin yanlış olduğu söylenmez.
            if (bulunan is null || !bulunan.AktifMi || !SifreGuvenligi.Dogrula(sifre, bulunan.SifreHash))
                throw new IsKuraliException("Kullanıcı adı veya şifre hatalı.");

            return bulunan;
        });

        Oturum.Ac(personel);
        return personel;
    }

    public void CikisYap() => Oturum.Kapat();
}