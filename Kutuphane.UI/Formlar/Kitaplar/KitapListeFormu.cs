using DevExpress.XtraEditors;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class KitapListeFormu : ListeFormuTabani<Kitap>
{
    private readonly KitapServisi _servis = new();

    public KitapListeFormu() : base("Kitaplar")
    {
    }

    protected override KayitServisi<Kitap> Servis => _servis;

    protected override void SutunlariOlustur()
    {
        SutunEkle(nameof(Kitap.ISBN), "ISBN");
        SutunEkle(nameof(Kitap.Ad), "Kitap Adı");
        SutunEkle(nameof(Kitap.YazarlarMetni), "Yazar(lar)");
        SutunEkle("Kategori.Ad", "Kategori");
        SutunEkle("Yayinevi.Ad", "Yayınevi");
        SutunEkle(nameof(Kitap.BasimYili), "Basım Yılı");
        SutunEkle(nameof(Kitap.ToplamKopyaSayisi), "Kopya");
        SutunEkle(nameof(Kitap.RaftakiKopyaSayisi), "Rafta");
    }

    protected override Kitap YeniKayitOlustur() => new();

    protected override XtraForm DuzenlemeFormuOlustur(Kitap kayit) =>
        new KitapDuzenlemeFormu(kayit, _servis);

    protected override string KayitAdi(Kitap kayit) => kayit.Ad;
}