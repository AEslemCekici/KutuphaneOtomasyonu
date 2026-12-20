using DevExpress.XtraEditors;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class YazarDuzenlemeFormu : DuzenlemeFormuTabani<Yazar>
{
    private TextEdit _txtAd = null!;
    private TextEdit _txtSoyad = null!;
    private TextEdit _txtUlke = null!;

    public YazarDuzenlemeFormu(Yazar kayit, YazarServisi servis)
        : base(kayit, servis, "Yazar")
    {
        ClientSize = new Size(460, 200);
    }

    protected override void AlanlariOlustur()
    {
        _txtAd = MetinAlani("Ad *", 100);
        _txtSoyad = MetinAlani("Soyad", 100);
        _txtUlke = MetinAlani("Ülke", 60);
    }

    protected override void KayittanDoldur()
    {
        _txtAd.Text = Kayit.Ad;
        _txtSoyad.Text = Kayit.Soyad;
        _txtUlke.Text = Kayit.Ulke;
    }

    protected override void KaydaAktar()
    {
        Kayit.Ad = _txtAd.Text;
        Kayit.Soyad = BossaNull(_txtSoyad.Text);
        Kayit.Ulke = BossaNull(_txtUlke.Text);
    }
}