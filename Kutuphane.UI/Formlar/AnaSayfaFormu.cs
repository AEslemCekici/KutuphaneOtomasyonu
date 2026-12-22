using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Kutuphane.Business;

namespace Kutuphane.UI;

/// <summary>Özet sayıların ve grafiklerin gösterildiği ana sayfa.</summary>
public class AnaSayfaFormu : XtraForm
{
    private readonly RaporServisi _servis = new();
    private readonly PanelControl _ustBar = new() { Dock = DockStyle.Top, Height = 48 };
    private readonly TableLayoutPanel _kutular = new() { Dock = DockStyle.Top, Height = 120, ColumnCount = 7, RowCount = 1, Padding = new Padding(6) };
    private readonly TableLayoutPanel _grafikler = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(6) };

    public AnaSayfaFormu()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Ana Sayfa";

        // Üst bar: karşılama ve yenile düğmesi
        _ustBar.BorderStyle = BorderStyles.NoBorder;
        var lblKarsilama = new LabelControl
        {
            Text = $"Hoş geldiniz, {Oturum.AktifPersonel?.AdSoyad}  ·  {DateTime.Now:dd MMMM yyyy, dddd}",
            Location = new Point(14, 14)
        };
        lblKarsilama.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblKarsilama.Appearance.Options.UseFont = true;
        var btnYenile = new SimpleButton { Text = "Yenile", Size = new Size(90, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        btnYenile.Location = new Point(_ustBar.Width - 100, 9);
        btnYenile.Click += (s, e) => Yenile();
        _ustBar.Controls.AddRange(new Control[] { lblKarsilama, btnYenile });

        // Kutular: 7 eşit sütun
        for (int i = 0; i < 7; i++)
            _kutular.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 7));
        _kutular.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        // Grafikler: 2x2 ızgara
        _grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _grafikler.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        _grafikler.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        Controls.Add(_kutular);
        Controls.Add(_ustBar);
        Controls.Add(_grafikler);
        _grafikler.BringToFront();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    private void Yenile()
    {
        try
        {
            GostergeOzeti ozet = _servis.Ozet();

            Temizle(_kutular);
            KutuEkle("Kitap", ozet.KitapSayisi.ToString(), 0);
            KutuEkle("Kopya", ozet.KopyaSayisi.ToString(), 1);
            KutuEkle("Ödünçte", ozet.OdunctekiKopya.ToString(), 2);
            KutuEkle("Geciken", ozet.GecikenOdunc.ToString(), 3, vurgula: ozet.GecikenOdunc > 0);
            KutuEkle("Aktif Üye", ozet.AktifUye.ToString(), 4);
            KutuEkle("Rezervasyon", ozet.BekleyenRezervasyon.ToString(), 5);
            KutuEkle("Ödenmemiş Ceza", $"{ozet.OdenmemisCeza:N0} TL", 6, vurgula: ozet.OdenmemisCeza > 0);

            Temizle(_grafikler);
            _grafikler.Controls.Add(Grafik("Kategorilere göre kitaplar", ViewType.Pie, _servis.KategoriDagilimi()), 0, 0);
            _grafikler.Controls.Add(Grafik("En çok okunan 5 kitap", ViewType.Bar, _servis.EnCokOkunanlar()), 1, 0);

            ChartControl gunluk = Grafik("Son 14 günde verilen ödünçler", ViewType.Line, _servis.GunlukOduncSayilari());
            _grafikler.Controls.Add(gunluk, 0, 1);
            _grafikler.SetColumnSpan(gunluk, 2);
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private static void Temizle(TableLayoutPanel panel)
    {
        List<Control> eskiler = panel.Controls.Cast<Control>().ToList();
        panel.Controls.Clear();
        foreach (Control eski in eskiler)
            eski.Dispose();
    }

    /// <summary>Üstte büyük bir sayı ve altında başlık olan özet kutusu.</summary>
    private void KutuEkle(string baslik, string deger, int sutun, bool vurgula = false)
    {
        var kutu = new PanelControl { Dock = DockStyle.Fill, Margin = new Padding(6) };

        var lblDeger = new LabelControl { Text = deger, Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None };
        lblDeger.Appearance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblDeger.Appearance.Options.UseFont = true;
        lblDeger.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        lblDeger.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        if (vurgula)
            lblDeger.Appearance.ForeColor = Color.Firebrick;

        var lblBaslik = new LabelControl { Text = baslik, Dock = DockStyle.Bottom, AutoSizeMode = LabelAutoSizeMode.None, Height = 26 };
        lblBaslik.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

        kutu.Controls.Add(lblDeger);
        kutu.Controls.Add(lblBaslik);
        _kutular.Controls.Add(kutu, sutun, 0);
    }

    /// <summary>Verilen türde (pasta, çubuk, çizgi) bir grafik oluşturur.</summary>
    private static ChartControl Grafik(string baslik, ViewType tur, List<GrafikVerisi> veriler)
    {
        var grafik = new ChartControl { Dock = DockStyle.Fill };

        var seri = new Series(baslik, tur);
        foreach (GrafikVerisi veri in veriler)
            seri.Points.Add(new SeriesPoint(veri.Etiket, veri.Deger));
        seri.LabelsVisibility = DefaultBoolean.True;
        if (tur == ViewType.Pie)
            seri.Label.TextPattern = "{A}: {V}";

        grafik.Series.Add(seri);
        // Sayılar tam sayı olduğu için eksen 1'er 1'er artsın (0,5 gibi değerler çıkmasın)
        if (grafik.Diagram is XYDiagram diyagram)
        {
            diyagram.AxisY.NumericScaleOptions.AutoGrid = false;
            diyagram.AxisY.NumericScaleOptions.GridSpacing = 1;
        }
        grafik.Titles.Add(new ChartTitle { Text = baslik });
        grafik.Legend.Visibility = tur == ViewType.Pie ? DefaultBoolean.True : DefaultBoolean.False;
        return grafik;
    }
}