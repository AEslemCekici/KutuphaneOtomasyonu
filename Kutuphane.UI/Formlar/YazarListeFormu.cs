using DevExpress.XtraEditors;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class YazarListeFormu : ListeFormuTabani<Yazar>
{
    private readonly YazarServisi _servis = new();

    public YazarListeFormu() : base("Yazarlar")
    {
    }

    protected override KayitServisi<Yazar> Servis => _servis;

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(Yazar.Ad), "Ad");
        SutunEkle(nameof(Yazar.Soyad), "Soyad");
        SutunEkle(nameof(Yazar.Ulke), "Ülke");
        TarihSutunuEkle(nameof(Yazar.KayitTarihi), "Kayıt Tarihi");
    }

    protected override Yazar YeniKayitOlustur() => new();

    protected override XtraForm DuzenlemeFormuOlustur(Yazar kayit) =>
        new YazarDuzenlemeFormu(kayit, _servis);

    protected override string KayitAdi(Yazar kayit) => kayit.AdSoyad;
}