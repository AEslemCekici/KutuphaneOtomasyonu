using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

/// <summary>Yöneticinin sistem ayarlarını değiştirdiği ekran.</summary>
public class AyarFormu : XtraForm
{
    private readonly AyarServisi _servis = new();
    private readonly SpinEdit _spnCeza = new();
    private readonly SpinEdit _spnBekleme = new();
    private readonly SpinEdit _spnUzatma = new();

    public AyarFormu()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Ayarlar";

        _spnCeza.Properties.IsFloatValue = true;
        _spnCeza.Properties.MinValue = 0;
        _spnCeza.Properties.MaxValue = 1000;
        _spnCeza.Properties.Increment = 0.5m;

        SayiAyarla(_spnBekleme, 1, 30);
        SayiAyarla(_spnUzatma, 1, 60);

        var yerlesim = new LayoutControl { Location = new Point(20, 20), Size = new Size(580, 250) };
        yerlesim.Root.AddItem("Günlük gecikme cezası (TL)", _spnCeza);
        yerlesim.Root.AddItem("Rezervasyon bekleme süresi (gün)", _spnBekleme);
        yerlesim.Root.AddItem("Kitabı bekleyen varken uzatma (gün)", _spnUzatma);

        var aciklama = new LabelControl
        {
            Text = "Gecikme cezası, kitap iade edilirken geciken her gün için yazılır.\n" +
                   "Bekleme süresi, iade edilen kitabın rezervasyon sahibine ayrıldığı gün sayısıdır.\n" +
                   "Değişiklikler kaydedildikten sonraki işlemlerde geçerli olur.",
            AutoSizeMode = LabelAutoSizeMode.Vertical
        };
        LayoutControlItem aciklamaOgesi = yerlesim.Root.AddItem(string.Empty, aciklama);
        aciklamaOgesi.TextVisible = false;

        var btnKaydet = new SimpleButton { Text = "Kaydet" };
        btnKaydet.Click += (s, e) => Kaydet();
        LayoutControlItem kaydetOgesi = yerlesim.Root.AddItem(string.Empty, btnKaydet);
        kaydetOgesi.TextVisible = false;
        kaydetOgesi.SizeConstraintsType = SizeConstraintsType.Custom;
        kaydetOgesi.MinSize = new Size(120, 32);
        kaydetOgesi.MaxSize = new Size(120, 32);

        Controls.Add(yerlesim);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            Ayar ayar = _servis.Getir();
            _spnCeza.Value = ayar.GunlukGecikmeCezasi;
            _spnBekleme.Value = ayar.RezervasyonBeklemeGun;
            _spnUzatma.Value = ayar.BekleyenVarkenUzatmaGun;
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private static void SayiAyarla(SpinEdit sayi, int enAz, int enCok)
    {
        sayi.Properties.IsFloatValue = false;
        sayi.Properties.MinValue = enAz;
        sayi.Properties.MaxValue = enCok;
    }

    private void Kaydet()
    {
        try
        {
            _servis.Kaydet(_spnCeza.Value, (int)_spnBekleme.Value, (int)_spnUzatma.Value);
            Mesaj.Bilgi("Ayarlar kaydedildi.");
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }
}