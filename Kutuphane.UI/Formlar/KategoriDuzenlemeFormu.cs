using DevExpress.XtraEditors;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class KategoriDuzenlemeFormu : DuzenlemeFormuTabani<Kategori>
{
    private TextEdit _txtAd = null!;
    private MemoEdit _txtAciklama = null!;

    public KategoriDuzenlemeFormu(Kategori kayit, KategoriServisi servis)
        : base(kayit, servis, "Kategori")
    {
        ClientSize = new Size(460, 220);
    }

    protected override void AlanlariOlustur()
    {
        _txtAd = MetinAlani("Ad *", 100);
        _txtAciklama = CokSatirliAlan("Açıklama", 500);
    }

    protected override void KayittanDoldur()
    {
        _txtAd.Text = Kayit.Ad;
        _txtAciklama.Text = Kayit.Aciklama;
    }

    protected override void KaydaAktar()
    {
        Kayit.Ad = _txtAd.Text;
        Kayit.Aciklama = BossaNull(_txtAciklama.Text);
    }
}