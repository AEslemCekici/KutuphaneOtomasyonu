using DevExpress.XtraEditors;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class YayineviListeFormu : ListeFormuTabani<Yayinevi>
{
    private readonly YayineviServisi _servis = new();

    public YayineviListeFormu() : base("Yayınevleri")
    {
    }

    protected override KayitServisi<Yayinevi> Servis => _servis;

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(Yayinevi.Ad), "Yayınevi Adı");
        SutunEkle(nameof(Yayinevi.Sehir), "Şehir");
        TarihSutunuEkle(nameof(Yayinevi.KayitTarihi), "Kayıt Tarihi");
    }

    protected override Yayinevi YeniKayitOlustur() => new();

    protected override XtraForm DuzenlemeFormuOlustur(Yayinevi kayit) =>
        new YayineviDuzenlemeFormu(kayit, _servis);

    protected override string KayitAdi(Yayinevi kayit) => kayit.Ad;
}