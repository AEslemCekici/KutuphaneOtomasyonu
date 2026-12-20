using DevExpress.XtraEditors;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class KategoriListeFormu : ListeFormuTabani<Kategori>
{
    private readonly KategoriServisi _servis = new();

    public KategoriListeFormu() : base("Kategoriler")
    {
    }

    protected override KayitServisi<Kategori> Servis => _servis;

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(Kategori.Ad), "Kategori Adı");
        SutunEkle(nameof(Kategori.Aciklama), "Açıklama");
        TarihSutunuEkle(nameof(Kategori.KayitTarihi), "Kayıt Tarihi");
    }

    protected override Kategori YeniKayitOlustur() => new();

    protected override XtraForm DuzenlemeFormuOlustur(Kategori kayit) =>
        new KategoriDuzenlemeFormu(kayit, _servis);

    protected override string KayitAdi(Kategori kayit) => kayit.Ad;
}