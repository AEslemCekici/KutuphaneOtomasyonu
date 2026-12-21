using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

/// <summary>Rezervasyon yapma, listeleme ve iptal ekranı.</summary>
public class RezervasyonFormu : XtraForm
{
    private readonly RezervasyonServisi _servis = new();
    private readonly PanelControl _ustPanel = new() { Dock = DockStyle.Top, Height = 92 };
    private readonly SearchLookUpEdit _lkpUye = new();
    private readonly SearchLookUpEdit _lkpKitap = new();
    private readonly CheckEdit _chkSadeceAktif = new();
    private readonly GridControl _liste = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;

    public RezervasyonFormu()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Rezervasyonlar";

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
        SecimleriYukle();
        Yenile();
    }

    // ---------------- Ekran düzeni ----------------

    private void UstPaneliOlustur()
    {
        _ustPanel.BorderStyle = BorderStyles.NoBorder;

        var lblUye = new LabelControl { Text = "Üye:", Location = new Point(12, 16) };
        _lkpUye.Location = new Point(50, 12);
        _lkpUye.Size = new Size(270, 24);
        _lkpUye.Properties.ValueMember = nameof(Uye.Id);
        _lkpUye.Properties.DisplayMember = nameof(Uye.AdSoyad);
        _lkpUye.Properties.NullText = "Üye seçin...";
        GridView uyeListesi = _lkpUye.Properties.View;
        uyeListesi.OptionsBehavior.AutoPopulateColumns = false;
        uyeListesi.Columns.AddVisible(nameof(Uye.UyeNo), "Üye No");
        uyeListesi.Columns.AddVisible(nameof(Uye.AdSoyad), "Ad Soyad");
        uyeListesi.Columns.AddVisible(nameof(Uye.UyeTipiAdi), "Tip");

        var lblKitap = new LabelControl { Text = "Kitap:", Location = new Point(335, 16) };
        _lkpKitap.Location = new Point(378, 12);
        _lkpKitap.Size = new Size(300, 24);
        _lkpKitap.Properties.ValueMember = nameof(Kitap.Id);
        _lkpKitap.Properties.DisplayMember = nameof(Kitap.Ad);
        _lkpKitap.Properties.NullText = "Kitap seçin...";
        GridView kitapListesi = _lkpKitap.Properties.View;
        kitapListesi.OptionsBehavior.AutoPopulateColumns = false;
        kitapListesi.Columns.AddVisible(nameof(Kitap.Ad), "Kitap");
        kitapListesi.Columns.AddVisible(nameof(Kitap.YazarlarMetni), "Yazar(lar)");
        kitapListesi.Columns.AddVisible(nameof(Kitap.ToplamKopyaSayisi), "Kopya");
        kitapListesi.Columns.AddVisible(nameof(Kitap.RaftakiKopyaSayisi), "Rafta");

        var btnRezervasyon = new SimpleButton { Text = "Rezervasyon Yap", Location = new Point(690, 9), Size = new Size(140, 30) };
        btnRezervasyon.Click += (s, e) => RezervasyonYap();

        _chkSadeceAktif.Properties.Caption = "Sadece aktif rezervasyonlar";
        _chkSadeceAktif.Checked = true;
        _chkSadeceAktif.Location = new Point(10, 56);
        _chkSadeceAktif.Size = new Size(230, 24);
        _chkSadeceAktif.CheckedChanged += (s, e) => Yenile();

        var btnIptal = new SimpleButton { Text = "Seçiliyi İptal Et", Location = new Point(250, 51), Size = new Size(140, 30) };
        btnIptal.Click += (s, e) => SeciliyiIptalEt();

        var btnYenile = new SimpleButton { Text = "Yenile", Location = new Point(398, 51), Size = new Size(90, 30) };
        btnYenile.Click += (s, e) => { SecimleriYukle(); Yenile(); };

        _ustPanel.Controls.AddRange(new Control[]
        {
            lblUye, _lkpUye, lblKitap, _lkpKitap, btnRezervasyon, _chkSadeceAktif, btnIptal, btnYenile
        });
    }

    private void ListeyiAyarla()
    {
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsBehavior.AutoPopulateColumns = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ColumnAutoWidth = true;
        _gorunum.OptionsFind.AlwaysVisible = true;
        _gorunum.OptionsFind.FindNullPrompt = "Kitap veya üye ile arayın...";

        _gorunum.Columns.AddVisible(nameof(RezervasyonSatiri.SiraNo), "Sıra");
        _gorunum.Columns.AddVisible(nameof(RezervasyonSatiri.KitapAdi), "Kitap");
        _gorunum.Columns.AddVisible(nameof(RezervasyonSatiri.UyeNo), "Üye No");
        _gorunum.Columns.AddVisible(nameof(RezervasyonSatiri.UyeAdSoyad), "Üye");
        _gorunum.Columns.AddVisible(nameof(RezervasyonSatiri.Telefon), "Telefon");
        _gorunum.Columns.AddVisible(nameof(RezervasyonSatiri.DurumAdi), "Durum");
        TarihSutunu(nameof(RezervasyonSatiri.KayitTarihi), "Tarih", "dd.MM.yyyy HH:mm");
        _gorunum.Columns.AddVisible(nameof(RezervasyonSatiri.AyrilanBarkod), "Ayrılan Kopya");
        TarihSutunu(nameof(RezervasyonSatiri.AyrilmaBitisTarihi), "Son Alma Tarihi", "dd.MM.yyyy");

        // Ayrılmış: yeşil, kapanmış: gri
        _gorunum.RowStyle += (s, e) =>
        {
            if (_gorunum.GetRow(e.RowHandle) is not RezervasyonSatiri satir)
                return;

            if (satir.Durum == RezervasyonDurumu.Ayrildi)
            {
                e.Appearance.ForeColor = Color.SeaGreen;
                e.HighPriority = true;
            }
            else if (!satir.AktifMi)
            {
                e.Appearance.ForeColor = Color.Gray;
                e.HighPriority = true;
            }
        };
    }

    private void TarihSutunu(string alan, string baslik, string bicim)
    {
        GridColumn sutun = _gorunum.Columns.AddVisible(alan, baslik);
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = bicim;
    }

    // ---------------- İşlemler ----------------

    private void SecimleriYukle()
    {
        try
        {
            _lkpUye.Properties.DataSource = new OduncServisi().AktifUyeler();
            _lkpKitap.Properties.DataSource = new KitapServisi().Listele();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void Yenile()
    {
        try
        {
            _liste.DataSource = _servis.Listele(_chkSadeceAktif.Checked);
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void RezervasyonYap()
    {
        if (_lkpUye.EditValue is not int uyeId || _lkpKitap.EditValue is not int kitapId)
        {
            Mesaj.Uyari("Lütfen üye ve kitap seçin.");
            return;
        }

        try
        {
            int sira = _servis.RezervasyonYap(uyeId, kitapId);
            Mesaj.Bilgi($"Rezervasyon yapıldı. Üye bu kitap için {sira}. sırada.\n\n" +
                        "Kitap iade edildiğinde üyeye ayrılacak; ayrılan kitap birkaç gün içinde alınmalıdır.");
            _lkpKitap.EditValue = null;
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void SeciliyiIptalEt()
    {
        if (_gorunum.GetFocusedRow() is not RezervasyonSatiri satir)
        {
            Mesaj.Uyari("Lütfen listeden bir rezervasyon seçin.");
            return;
        }

        if (!Mesaj.Onay($"{satir.UyeAdSoyad} adlı üyenin '{satir.KitapAdi}' rezervasyonu iptal edilsin mi?"))
            return;

        try
        {
            _servis.IptalEt(satir.Id);
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }
}