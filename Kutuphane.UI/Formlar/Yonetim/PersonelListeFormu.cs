using DevExpress.XtraEditors;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class PersonelListeFormu : ListeFormuTabani<Personel>
{
    private readonly PersonelServisi _servis = new();

    public PersonelListeFormu() : base("Personel")
    {
    }

    protected override KayitServisi<Personel> Servis => _servis;

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(Personel.KullaniciAdi), "Kullanıcı Adı");
        SutunEkle(nameof(Personel.Ad), "Ad");
        SutunEkle(nameof(Personel.Soyad), "Soyad");
        SutunEkle(nameof(Personel.Rol), "Rol");
        SutunEkle(nameof(Personel.Telefon), "Telefon");
        SutunEkle(nameof(Personel.Eposta), "E-posta");
        TarihSutunuEkle(nameof(Personel.KayitTarihi), "Kayıt Tarihi");
    }

    protected override Personel YeniKayitOlustur() => new() { Rol = PersonelRol.Gorevli };

    protected override XtraForm DuzenlemeFormuOlustur(Personel kayit) =>
        new PersonelDuzenlemeFormu(kayit, _servis);

    protected override string KayitAdi(Personel kayit) => $"{kayit.AdSoyad} ({kayit.KullaniciAdi})";
}