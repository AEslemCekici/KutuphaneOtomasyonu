using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

/// <summary>Üyeye kitap ödünç verme ekranı.</summary>
public class OduncVerFormu : XtraForm
{
    private readonly OduncServisi _servis = new();
    private readonly PanelControl _ustPanel = new() { Dock = DockStyle.Top, Height = 150 };
    private readonly SearchLookUpEdit _lkpUye = new();
    private readonly LabelControl _lblBilgi = new();
    private readonly LabelControl _lblSonuc = new();
    private readonly TextEdit _txtBarkod = new();
    private readonly GridControl _liste = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;

    public OduncVerFormu()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Ödünç Ver";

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
        UyeleriYukle();
        UyeDurumunuGoster();
    }

    // ---------------- Ekran düzeni ----------------

    private void UstPaneliOlustur()
    {
        _ustPanel.BorderStyle = BorderStyles.NoBorder;

        // 1) Üye seçimi (ad, soyad, üye no ile aranabilir)
        var lblUye = new LabelControl { Text = "1) Üye seçin:", Location = new Point(12, 16) };
        _lkpUye.Location = new Point(140, 12);
        _lkpUye.Size = new Size(380, 24);
        _lkpUye.Properties.ValueMember = nameof(Uye.Id);
        _lkpUye.Properties.DisplayMember = nameof(Uye.AdSoyad);
        _lkpUye.Properties.NullText = "Ad, soyad veya üye no ile arayın...";
        GridView uyeListesi = _lkpUye.Properties.View;
        uyeListesi.OptionsBehavior.AutoPopulateColumns = false;
        uyeListesi.Columns.AddVisible(nameof(Uye.UyeNo), "Üye No");
        uyeListesi.Columns.AddVisible(nameof(Uye.AdSoyad), "Ad Soyad");
        uyeListesi.Columns.AddVisible(nameof(Uye.UyeTipiAdi), "Tip");
        uyeListesi.Columns.AddVisible(nameof(Uye.Telefon), "Telefon");
        _lkpUye.EditValueChanged += (s, e) => UyeDurumunuGoster();

        // Üye özeti
        _lblBilgi.Location = new Point(140, 46);
        _lblSonuc.Location = new Point(140, 70);
        _lblSonuc.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        _lblSonuc.Appearance.Options.UseFont = true;

        // 2) Barkod
        var lblBarkod = new LabelControl { Text = "2) Kopya barkodu:", Location = new Point(12, 110) };
        _txtBarkod.Location = new Point(140, 106);
        _txtBarkod.Size = new Size(180, 24);
        _txtBarkod.Properties.CharacterCasing = CharacterCasing.Upper;
        _txtBarkod.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                OduncVer();
            }
        };

        var btnKopyaAra = new SimpleButton { Text = "Kopya Ara...", Location = new Point(330, 103), Size = new Size(105, 30) };
        btnKopyaAra.Click += (s, e) => KopyaAra();

        var btnOduncVer = new SimpleButton { Text = "Ödünç Ver", Location = new Point(445, 103), Size = new Size(110, 30) };
        btnOduncVer.Click += (s, e) => OduncVer();

        _ustPanel.Controls.AddRange(new Control[]
        {
            lblUye, _lkpUye, _lblBilgi, _lblSonuc, lblBarkod, _txtBarkod, btnKopyaAra, btnOduncVer
        });
    }

    private void ListeyiAyarla()
    {
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsBehavior.AutoPopulateColumns = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ColumnAutoWidth = true;

        _gorunum.Columns.AddVisible(nameof(OduncSatiri.Barkod), "Barkod");
        _gorunum.Columns.AddVisible(nameof(OduncSatiri.KitapAdi), "Kitap");
        TarihSutunu(nameof(OduncSatiri.VerilisTarihi), "Veriliş");
        TarihSutunu(nameof(OduncSatiri.SonIadeTarihi), "Son İade");
        _gorunum.Columns.AddVisible(nameof(OduncSatiri.UzatmaSayisi), "Uzatma");
        _gorunum.Columns.AddVisible(nameof(OduncSatiri.GecikmeGunu), "Gecikme (gün)");

        // Gecikmiş satırlar kırmızı
        _gorunum.RowStyle += (s, e) =>
        {
            if (_gorunum.GetRow(e.RowHandle) is OduncSatiri { GeciktiMi: true })
            {
                e.Appearance.ForeColor = Color.Firebrick;
                e.HighPriority = true;
            }
        };
    }

    private void TarihSutunu(string alan, string baslik)
    {
        GridColumn sutun = _gorunum.Columns.AddVisible(alan, baslik);
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
    }

    // ---------------- İşlemler ----------------

    private void UyeleriYukle()
    {
        try
        {
            _lkpUye.Properties.DataSource = _servis.AktifUyeler();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void UyeDurumunuGoster()
    {
        if (_lkpUye.EditValue is not int uyeId)
        {
            _lblBilgi.Text = "Önce bir üye seçin.";
            _lblSonuc.Text = string.Empty;
            _liste.DataSource = null;
            return;
        }

        try
        {
            UyeOduncDurumu durum = _servis.UyeDurumu(uyeId);
            Uye uye = durum.Uye;

            _lblBilgi.Text =
                $"{uye.UyeNo}  ·  {uye.UyeTipiAdi}  ·  Limit: {uye.OduncLimiti} kitap / {uye.OduncSuresiGun} gün  ·  " +
                $"Üzerindeki: {durum.AktifOduncler.Count}  ·  Kalan hak: {durum.KalanHak}  ·  " +
                $"Ödenmemiş ceza: {durum.OdenmemisCeza:N2} TL";

            if (durum.KitapAlabilirMi)
            {
                _lblSonuc.Text = "✔ Kitap alabilir";
                _lblSonuc.Appearance.ForeColor = Color.SeaGreen;
            }
            else
            {
                _lblSonuc.Text = "✖ " + durum.EngelNedeni;
                _lblSonuc.Appearance.ForeColor = Color.Firebrick;
            }

            _liste.DataSource = durum.AktifOduncler;
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void KopyaAra()
    {
        using var secim = new KopyaSecimFormu();
        if (secim.ShowDialog(this) == DialogResult.OK)
            _txtBarkod.Text = secim.SecilenBarkod;
    }

    private void OduncVer()
    {
        if (_lkpUye.EditValue is not int uyeId)
        {
            Mesaj.Uyari("Lütfen önce bir üye seçin.");
            _lkpUye.Focus();
            return;
        }

        try
        {
            OduncIslemi odunc = _servis.OduncVer(uyeId, _txtBarkod.Text);
            Mesaj.Bilgi($"Kitap ödünç verildi.\n\nSon iade tarihi: {odunc.SonIadeTarihi:dd.MM.yyyy dddd}");
            _txtBarkod.Text = string.Empty;
            UyeDurumunuGoster();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
        finally
        {
            _txtBarkod.Focus();
        }
    }
}