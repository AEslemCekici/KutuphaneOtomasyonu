using DevExpress.XtraEditors;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class YayineviDuzenlemeFormu : DuzenlemeFormuTabani<Yayinevi>
{
    private TextEdit _txtAd = null!;
    private TextEdit _txtSehir = null!;

    public YayineviDuzenlemeFormu(Yayinevi kayit, YayineviServisi servis)
        : base(kayit, servis, "Yayınevi")
    {
        ClientSize = new Size(460, 170);
    }

    protected override void AlanlariOlustur()
    {
        _txtAd = MetinAlani("Ad *", 150);
        _txtSehir = MetinAlani("Şehir", 60);
    }

    protected override void KayittanDoldur()
    {
        _txtAd.Text = Kayit.Ad;
        _txtSehir.Text = Kayit.Sehir;
    }

    protected override void KaydaAktar()
    {
        Kayit.Ad = _txtAd.Text;
        Kayit.Sehir = BossaNull(_txtSehir.Text);
    }
}