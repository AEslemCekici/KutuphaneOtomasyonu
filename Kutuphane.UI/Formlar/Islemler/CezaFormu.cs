using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Business;

namespace Kutuphane.UI;

/// <summary>Ceza listeleme, tahsil ve (yönetici) kaldırma ekranı.</summary>
public class CezaFormu : XtraForm
{
    private readonly CezaServisi _servis = new();
    private readonly PanelControl _ustPanel = new() { Dock = DockStyle.Top, Height = 52 };
    private readonly CheckEdit _chkOdenmemis = new();
    private readonly GridControl _liste = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;

    public CezaFormu()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Cezalar";

        _gorunum = new GridView(_liste);
        _liste.MainView = _gorunum;

        UstPaneliOlustur();
        ListeyiAyarla();

        Controls.Add(_ustPanel);
        Controls.Add(_liste);
        _liste.BringToFront();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Yenile();
    }

    private void UstPaneliOlustur()
    {
        _ustPanel.BorderStyle = BorderStyles.NoBorder;

        _chkOdenmemis.Properties.Caption = "Sadece ödenmemişler";
        _chkOdenmemis.Checked = true;
        _chkOdenmemis.Location = new Point(10, 14);
        _chkOdenmemis.Size = new Size(200, 24);
        _chkOdenmemis.CheckedChanged += (s, e) => Yenile();

        var btnTahsil = new SimpleButton { Text = "Tahsil Et", Location = new Point(220, 9), Size = new Size(110, 30) };
        btnTahsil.Click += (s, e) => TahsilEt();

        var btnKaldir = new SimpleButton { Text = "Cezayı Kaldır", Location = new Point(338, 9), Size = new Size(120, 30) };
        btnKaldir.Click += (s, e) => Kaldir();
        btnKaldir.Visible = Oturum.YoneticiMi;   // Sadece yönetici görür

        var btnYenile = new SimpleButton { Text = "Yenile", Location = new Point(466, 9), Size = new Size(90, 30) };
        btnYenile.Click += (s, e) => Yenile();

        _ustPanel.Controls.AddRange(new Control[] { _chkOdenmemis, btnTahsil, btnKaldir, btnYenile });
    }

    private void ListeyiAyarla()
    {
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsBehavior.AutoPopulateColumns = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ColumnAutoWidth = true;
        _gorunum.OptionsView.ShowFooter = true;
        _gorunum.OptionsFind.AlwaysVisible = true;
        _gorunum.OptionsFind.FindNullPrompt = "Üye veya kitap ile arayın...";

        _gorunum.Columns.AddVisible(nameof(CezaSatiri.UyeNo), "Üye No");
        _gorunum.Columns.AddVisible(nameof(CezaSatiri.UyeAdSoyad), "Üye");
        _gorunum.Columns.AddVisible(nameof(CezaSatiri.Tur), "Tür");
        _gorunum.Columns.AddVisible(nameof(CezaSatiri.KitapAdi), "Kitap");

        GridColumn tutar = _gorunum.Columns.AddVisible(nameof(CezaSatiri.Tutar), "Tutar (TL)");
        tutar.DisplayFormat.FormatType = FormatType.Numeric;
        tutar.DisplayFormat.FormatString = "n2";
        tutar.Summary.Add(SummaryItemType.Sum, nameof(CezaSatiri.Tutar), "Toplam: {0:n2} TL");

        _gorunum.Columns.AddVisible(nameof(CezaSatiri.Aciklama), "Açıklama");
        TarihSutunu(nameof(CezaSatiri.Tarih), "Tarih");
        _gorunum.Columns.AddVisible(nameof(CezaSatiri.OdendiMi), "Ödendi");
        TarihSutunu(nameof(CezaSatiri.OdemeTarihi), "Ödeme Tarihi");
    }

    private void TarihSutunu(string alan, string baslik)
    {
        GridColumn sutun = _gorunum.Columns.AddVisible(alan, baslik);
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
    }

    private void Yenile()
    {
        try
        {
            _liste.DataSource = _servis.Listele(_chkOdenmemis.Checked);
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private CezaSatiri? SeciliCeza()
    {
        if (_gorunum.GetFocusedRow() is CezaSatiri satir)
            return satir;

        Mesaj.Uyari("Lütfen listeden bir ceza seçin.");
        return null;
    }

    private void TahsilEt()
    {
        if (SeciliCeza() is not CezaSatiri ceza)
            return;

        if (!Mesaj.Onay($"{ceza.UyeAdSoyad} adlı üyenin {ceza.Tutar:N2} TL cezası tahsil edildi olarak işaretlensin mi?"))
            return;

        try
        {
            _servis.TahsilEt(ceza.Id);
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void Kaldir()
    {
        if (SeciliCeza() is not CezaSatiri ceza)
            return;

        if (!Mesaj.Onay($"{ceza.UyeAdSoyad} adlı üyenin {ceza.Tutar:N2} TL cezası tamamen kaldırılsın mı?\n\n(Bu işlem hatalı yazılmış cezalar içindir.)"))
            return;

        try
        {
            _servis.Kaldir(ceza.Id);
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }
}