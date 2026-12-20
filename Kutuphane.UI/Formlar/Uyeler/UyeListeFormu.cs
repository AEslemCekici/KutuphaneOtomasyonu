using DevExpress.XtraEditors;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class UyeListeFormu : ListeFormuTabani<Uye>
{
    private readonly UyeServisi _servis = new();

    public UyeListeFormu() : base("Üyeler")
    {
    }

    protected override KayitServisi<Uye> Servis => _servis;

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(Uye.UyeNo), "Üye No");
        SutunEkle(nameof(Uye.Ad), "Ad");
        SutunEkle(nameof(Uye.Soyad), "Soyad");
        SutunEkle(nameof(Uye.UyeTipiAdi), "Üye Tipi");
        SutunEkle(nameof(Uye.Telefon), "Telefon");
        SutunEkle(nameof(Uye.Eposta), "E-posta");
        TarihSutunuEkle(nameof(Uye.KayitTarihi), "Üyelik Tarihi");
    }

    // Varsayılan tip öğrenci; kullanıcı pencerede değiştirebilir.
    protected override Uye YeniKayitOlustur() => new OgrenciUye();

    protected override XtraForm DuzenlemeFormuOlustur(Uye kayit) =>
        new UyeDuzenlemeFormu(kayit, _servis);

    protected override string KayitAdi(Uye kayit) => kayit.AdSoyad;
}