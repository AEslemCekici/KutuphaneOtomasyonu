using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Business;

namespace Kutuphane.UI;

/// <summary>İade alma, hasarlı/kayıp bildirme ve süre uzatma ekranı.</summary>
public class IadeFormu : XtraForm
{
    private readonly OduncServisi _servis = new();
    private readonly PanelControl _ustPanel = new() { Dock = DockStyle.Top, Height = 92 };
    private readonly TextEdit _txtBarkod = new();
    private readonly CheckEdit _chkGecikenler = new();
    private readonly LabelControl _lblOzet = new();
    private readonly GridControl _liste = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;

    public IadeFormu()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "İade Al / Uzat";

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

    // ---------------- Ekran düzeni ----------------

    private void UstPaneliOlustur()
    {
        _ustPanel.BorderStyle = BorderStyles.NoBorder;

        var lblBarkod = new LabelControl { Text = "Kopya barkodu:", Location = new Point(12, 16) };
        _txtBarkod.Location = new Point(110, 12);
        _txtBarkod.Size = new Size(160, 24);
        _txtBarkod.Properties.CharacterCasing = CharacterCasing.Upper;
        _txtBarkod.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                IadeAl(IadeTuru.Normal);
            }
        };

        SimpleButton Dugme(string metin, int x, int genislik, Action tiklama)
        {
            var dugme = new SimpleButton { Text = metin, Location = new Point(x, 9), Size = new Size(genislik, 30) };
            dugme.Click += (s, e) => tiklama();
            return dugme;
        }

        var btnIade = Dugme("İade Al", 280, 100, () => IadeAl(IadeTuru.Normal));
        var btnHasarli = Dugme("Hasarlı İade", 388, 110, () => IadeAl(IadeTuru.Hasarli));
        var btnKayip = Dugme("Kayıp Bildir", 506, 110, () => IadeAl(IadeTuru.Kayip));
        var btnUzat = Dugme("Süre Uzat", 624, 100, SureUzat);
        var btnYenile = Dugme("Yenile", 732, 90, Yenile);

        _chkGecikenler.Properties.Caption = "Sadece gecikenleri göster";
        _chkGecikenler.Location = new Point(10, 56);
        _chkGecikenler.Size = new Size(220, 24);
        _chkGecikenler.CheckedChanged += (s, e) =>
            _gorunum.ActiveFilterString = _chkGecikenler.Checked ? "[GecikmeGunu] > 0" : string.Empty;

        _lblOzet.Location = new Point(250, 60);

        _ustPanel.Controls.AddRange(new Control[]
        {
            lblBarkod, _txtBarkod, btnIade, btnHasarli, btnKayip, btnUzat, btnYenile, _chkGecikenler, _lblOzet
        });
    }

    private void ListeyiAyarla()
    {
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsBehavior.AutoPopulateColumns = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ColumnAutoWidth = true;
        _gorunum.OptionsFind.AlwaysVisible = true;
        _gorunum.OptionsFind.FindNullPrompt = "Kitap, üye veya barkod ile arayın...";

        _gorunum.Columns.AddVisible(nameof(OduncSatiri.Barkod), "Barkod");
        _gorunum.Columns.AddVisible(nameof(OduncSatiri.KitapAdi), "Kitap");
        _gorunum.Columns.AddVisible(nameof(OduncSatiri.UyeNo), "Üye No");
        _gorunum.Columns.AddVisible(nameof(OduncSatiri.UyeAdSoyad), "Üye");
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

        // Satıra tıklayınca barkod kutusu dolsun
        _gorunum.RowClick += (s, e) =>
        {
            if (_gorunum.GetRow(e.RowHandle) is OduncSatiri satir)
                _txtBarkod.Text = satir.Barkod;
        };
    }

    private void TarihSutunu(string alan, string baslik)
    {
        GridColumn sutun = _gorunum.Columns.AddVisible(alan, baslik);
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
    }

    // ---------------- İşlemler ----------------

    private void Yenile()
    {
        try
        {
            List<OduncSatiri> oduncler = _servis.AktifOduncler();
            _liste.DataSource = oduncler;
            _lblOzet.Text = $"Ödünçteki kitap: {oduncler.Count}   ·   Geciken: {oduncler.Count(o => o.GeciktiMi)}";
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void IadeAl(IadeTuru tur)
    {
        string barkod = _txtBarkod.Text.Trim();

        if (tur != IadeTuru.Normal)
        {
            if (barkod.Length == 0)
            {
                Mesaj.Uyari("Lütfen bir barkod girin veya listeden bir satır seçin.");
                return;
            }

            string durum = tur == IadeTuru.Kayip ? "KAYIP" : "HASARLI";
            if (!Mesaj.Onay($"{barkod} barkodlu kopya {durum} olarak işaretlenecek ve üyeye kitap bedeli kadar ceza yazılacak.\n\nDevam edilsin mi?"))
                return;
        }

        try
        {
            IadeSonucu sonuc = _servis.IadeAl(barkod, tur);

            string mesaj = $"'{sonuc.KitapAdi}' iade alındı.\nÜye: {sonuc.UyeAdSoyad}";
            if (sonuc.GecikmeGunu > 0)
                mesaj += $"\n\nGecikme: {sonuc.GecikmeGunu} gün";
            if (sonuc.CezaTutari > 0)
                mesaj += $"\nÜyeye yazılan ceza: {sonuc.CezaTutari:N2} TL";

            if (sonuc.RezervasyonBilgisi is not null)
                Mesaj.Uyari(mesaj + "\n\n⚠ " + sonuc.RezervasyonBilgisi);
            else
                Mesaj.Bilgi(mesaj);

            _txtBarkod.Text = string.Empty;
            Yenile();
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

    private void SureUzat()
    {
        if (_gorunum.GetFocusedRow() is not OduncSatiri satir)
        {
            Mesaj.Uyari("Lütfen listeden süresi uzatılacak kaydı seçin.");
            return;
        }

        try
        {
            var (yeniTarih, bekleyenVardi) = _servis.SureUzat(satir.OduncId);

            string mesaj = $"'{satir.KitapAdi}' için süre uzatıldı.\nYeni son iade tarihi: {yeniTarih:dd.MM.yyyy dddd}";
            if (bekleyenVardi)
                mesaj += "\n\nBu kitabı bekleyen başka bir üye olduğu için kısa süreli uzatma yapıldı.";

            Mesaj.Bilgi(mesaj);
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }
}