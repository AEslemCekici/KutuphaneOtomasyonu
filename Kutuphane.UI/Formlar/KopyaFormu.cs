using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

/// <summary>Bir kitabın barkodlu kopyalarını yöneten pencere.</summary>
public class KopyaFormu : XtraForm
{
    private readonly int _kitapId;
    private readonly KopyaServisi _servis = new();
    private readonly GridControl _liste = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;
    private readonly PanelControl _ustPanel = new() { Dock = DockStyle.Top, Height = 48 };
    private readonly SpinEdit _spnAdet = new();
    private readonly TextEdit _txtRaf = new();

    /// <summary>Pencerede bir değişiklik yapıldıysa kitap listesi yenilenir.</summary>
    public bool DegisiklikYapildi { get; private set; }

    public KopyaFormu(int kitapId, string kitapAdi)
    {
        _kitapId = kitapId;

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = $"Kopyalar - {kitapAdi}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(640, 420);
        MinimizeBox = false;
        ShowInTaskbar = false;

        _gorunum = new GridView(_liste);
        _liste.MainView = _gorunum;
        ListeyiAyarla();
        UstPaneliOlustur();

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

        var lblAdet = new LabelControl { Text = "Adet:", Location = new Point(10, 16) };
        _spnAdet.Location = new Point(48, 12);
        _spnAdet.Size = new Size(60, 24);
        _spnAdet.Properties.MinValue = 1;
        _spnAdet.Properties.MaxValue = 50;
        _spnAdet.Properties.IsFloatValue = false;
        _spnAdet.Value = 1;

        var lblRaf = new LabelControl { Text = "Raf:", Location = new Point(122, 16) };
        _txtRaf.Location = new Point(152, 12);
        _txtRaf.Size = new Size(90, 24);
        _txtRaf.Properties.MaxLength = 20;

        var btnEkle = new SimpleButton { Text = "Kopya Ekle", Location = new Point(255, 9), Size = new Size(105, 30) };
        btnEkle.Click += (s, e) => KopyaEkle();

        var btnSil = new SimpleButton { Text = "Seçiliyi Sil", Location = new Point(368, 9), Size = new Size(105, 30) };
        btnSil.Click += (s, e) => SeciliyiSil();

        _ustPanel.Controls.AddRange(new Control[] { lblAdet, _spnAdet, lblRaf, _txtRaf, btnEkle, btnSil });
    }

    private void ListeyiAyarla()
    {
        _gorunum.OptionsBehavior.AutoPopulateColumns = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ColumnAutoWidth = true;

        GridColumn barkod = _gorunum.Columns.AddVisible(nameof(KitapKopyasi.Barkod), "Barkod");
        barkod.OptionsColumn.AllowEdit = false;

        _gorunum.Columns.AddVisible(nameof(KitapKopyasi.RafKonumu), "Raf Konumu (düzenlenebilir)");

        // Durum sütunu: enum seçeneklerinden oluşan açılır liste
        var durumSecici = new RepositoryItemImageComboBox();
        durumSecici.Items.AddEnum<KopyaDurumu>();
        _liste.RepositoryItems.Add(durumSecici);
        GridColumn durum = _gorunum.Columns.AddVisible(nameof(KitapKopyasi.Durum), "Durum (düzenlenebilir)");
        durum.ColumnEdit = durumSecici;

        // Hücre değişince hemen kaydet
        _gorunum.CellValueChanged += (s, e) => SatiriKaydet(e.RowHandle);
    }

    private void Yenile()
    {
        try
        {
            _liste.DataSource = _servis.KitabinKopyalari(_kitapId);
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void KopyaEkle()
    {
        try
        {
            _servis.KopyaEkle(_kitapId, (int)_spnAdet.Value, _txtRaf.Text);
            DegisiklikYapildi = true;
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void SatiriKaydet(int satir)
    {
        if (_gorunum.GetRow(satir) is not KitapKopyasi kopya)
            return;

        try
        {
            _servis.KopyaGuncelle(kopya.Id, kopya.RafKonumu, kopya.Durum);
            DegisiklikYapildi = true;
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
            // Değişiklik geri alınır: liste veritabanındaki haliyle yeniden yüklenir.
            BeginInvoke(new Action(Yenile));
        }
    }

    private void SeciliyiSil()
    {
        if (_gorunum.GetFocusedRow() is not KitapKopyasi kopya)
        {
            Mesaj.Uyari("Lütfen bir kopya seçin.");
            return;
        }

        if (!Mesaj.Onay($"{kopya.Barkod} barkodlu kopya silinsin mi?"))
            return;

        try
        {
            _servis.KopyaSil(kopya.Id);
            DegisiklikYapildi = true;
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }
}