using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

/// <summary>Yapay zeka destekli kitap önerisi ve doğal dille arama ekranı.</summary>
public class KitapAsistaniFormu : XtraForm
{
    private readonly KitapAsistani _asistan = new();

    // Öneri sekmesi
    private readonly SearchLookUpEdit _lkpUye = new();
    private readonly SimpleButton _btnOneri = new();
    private readonly LabelControl _lblOneriDurum = new();
    private GridControl _oneriListesi = null!;

    // Arama sekmesi
    private readonly TextEdit _txtArama = new();
    private readonly SimpleButton _btnAra = new();
    private readonly LabelControl _lblAramaDurum = new();
    private GridControl _aramaListesi = null!;

    public KitapAsistaniFormu()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Kitap Asistanı";

        var sekmeler = new XtraTabControl { Dock = DockStyle.Fill };
        sekmeler.TabPages.Add(OneriSekmesiOlustur());
        sekmeler.TabPages.Add(AramaSekmesiOlustur());
        Controls.Add(sekmeler);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            _lkpUye.Properties.DataSource = new OduncServisi().AktifUyeler();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    // ======================= Öneri sekmesi =======================

    private XtraTabPage OneriSekmesiOlustur()
    {
        var sekme = new XtraTabPage { Text = "Kitap Önerisi" };
        var ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 84, BorderStyle = BorderStyles.NoBorder };

        var lblUye = new LabelControl { Text = "Üye:", Location = new Point(12, 16) };
        _lkpUye.Location = new Point(50, 12);
        _lkpUye.Size = new Size(320, 24);
        _lkpUye.Properties.ValueMember = nameof(Uye.Id);
        _lkpUye.Properties.DisplayMember = nameof(Uye.AdSoyad);
        _lkpUye.Properties.NullText = "Öneri yapılacak üyeyi seçin...";
        GridView uyeListesi = _lkpUye.Properties.View;
        uyeListesi.OptionsBehavior.AutoPopulateColumns = false;
        uyeListesi.Columns.AddVisible(nameof(Uye.UyeNo), "Üye No");
        uyeListesi.Columns.AddVisible(nameof(Uye.AdSoyad), "Ad Soyad");
        uyeListesi.Columns.AddVisible(nameof(Uye.UyeTipiAdi), "Tip");

        _btnOneri.Text = "Öneri Al";
        _btnOneri.Location = new Point(380, 9);
        _btnOneri.Size = new Size(110, 30);
        _btnOneri.Click += async (s, e) => await OneriAlAsync();

        _lblOneriDurum.Location = new Point(12, 54);
        _lblOneriDurum.Text = "Yapay zeka, üyenin okuduğu kitaplara bakarak kütüphanedeki kitaplardan öneri yapar.";

        ustPanel.Controls.AddRange(new Control[] { lblUye, _lkpUye, _btnOneri, _lblOneriDurum });

        _oneriListesi = ListeOlustur(
            (nameof(AsistanKitapSatiri.KitapAdi), "Kitap"),
            (nameof(AsistanKitapSatiri.Yazarlar), "Yazar(lar)"),
            (nameof(AsistanKitapSatiri.Kategori), "Kategori"),
            (nameof(AsistanKitapSatiri.RaftakiKopya), "Rafta"),
            (nameof(AsistanKitapSatiri.Not), "Neden bu kitap?"));

        sekme.Controls.Add(ustPanel);
        sekme.Controls.Add(_oneriListesi);
        _oneriListesi.BringToFront();
        return sekme;
    }

    private async Task OneriAlAsync()
    {
        if (_lkpUye.EditValue is not int uyeId)
        {
            Mesaj.Uyari("Lütfen bir üye seçin.");
            return;
        }

        IsleniyorGoster(_btnOneri, _lblOneriDurum, true);
        try
        {
            List<AsistanKitapSatiri> oneriler = await _asistan.OneriGetirAsync(uyeId);
            _oneriListesi.DataSource = oneriler;
            _lblOneriDurum.Text = $"✔ {oneriler.Count} kitap önerildi.";
        }
        catch (Exception ex)
        {
            _lblOneriDurum.Text = "Öneri alınamadı.";
            Mesaj.HataGoster(ex);
        }
        finally
        {
            IsleniyorGoster(_btnOneri, _lblOneriDurum, false);
        }
    }

    // ======================= Arama sekmesi =======================

    private XtraTabPage AramaSekmesiOlustur()
    {
        var sekme = new XtraTabPage { Text = "Doğal Dille Arama" };
        var ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 106, BorderStyle = BorderStyles.NoBorder };

        var lblArama = new LabelControl { Text = "Ne arıyorsunuz?", Location = new Point(12, 16) };
        _txtArama.Location = new Point(115, 12);
        _txtArama.Size = new Size(460, 24);
        _txtArama.Properties.MaxLength = 300;
        _txtArama.Properties.NullValuePrompt = "Örn: 200 sayfadan kısa Türk romanları";
        _txtArama.KeyDown += async (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await AraAsync();
            }
        };

        _btnAra.Text = "Ara";
        _btnAra.Location = new Point(585, 9);
        _btnAra.Size = new Size(100, 30);
        _btnAra.Click += async (s, e) => await AraAsync();

        var lblOrnek = new LabelControl
        {
            Text = "Örnekler:  çocuklar için bir kitap  ·  Türk yazarların romanları  ·  evren ve bilim hakkında kitaplar",
            Location = new Point(115, 46)
        };
        lblOrnek.Appearance.ForeColor = Color.Gray;

        _lblAramaDurum.Location = new Point(12, 76);

        ustPanel.Controls.AddRange(new Control[] { lblArama, _txtArama, _btnAra, lblOrnek, _lblAramaDurum });

        _aramaListesi = ListeOlustur(
            (nameof(AsistanKitapSatiri.KitapAdi), "Kitap"),
            (nameof(AsistanKitapSatiri.Yazarlar), "Yazar(lar)"),
            (nameof(AsistanKitapSatiri.Kategori), "Kategori"),
            (nameof(AsistanKitapSatiri.SayfaSayisi), "Sayfa"),
            (nameof(AsistanKitapSatiri.BasimYili), "Basım Yılı"),
            (nameof(AsistanKitapSatiri.RaftakiKopya), "Rafta"));

        sekme.Controls.Add(ustPanel);
        sekme.Controls.Add(_aramaListesi);
        _aramaListesi.BringToFront();
        return sekme;
    }

    private async Task AraAsync()
    {
        IsleniyorGoster(_btnAra, _lblAramaDurum, true);
        try
        {
            KitapAramaSonucu sonuc = await _asistan.AraAsync(_txtArama.Text);
            _aramaListesi.DataSource = sonuc.Kitaplar;
            _lblAramaDurum.Text = sonuc.Kitaplar.Count > 0
                ? $"✔ {sonuc.Kitaplar.Count} kitap bulundu.  Yorum: {sonuc.Aciklama}"
                : $"Uygun kitap bulunamadı.  Yorum: {sonuc.Aciklama}";
        }
        catch (Exception ex)
        {
            _lblAramaDurum.Text = "Arama yapılamadı.";
            Mesaj.HataGoster(ex);
        }
        finally
        {
            IsleniyorGoster(_btnAra, _lblAramaDurum, false);
        }
    }

    // ======================= Ortak =======================

    /// <summary>İstenen sütunlarla salt okunur bir liste oluşturur; "Neden" sütunu çok satırlı gösterilir.</summary>
    private static GridControl ListeOlustur(params (string Alan, string Baslik)[] sutunlar)
    {
        var liste = new GridControl { Dock = DockStyle.Fill };
        var gorunum = new GridView(liste);
        liste.MainView = gorunum;

        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsBehavior.AutoPopulateColumns = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ColumnAutoWidth = true;
        gorunum.OptionsView.RowAutoHeight = true;

        var cokSatirli = new RepositoryItemMemoEdit { WordWrap = true };
        liste.RepositoryItems.Add(cokSatirli);

        foreach ((string alan, string baslik) in sutunlar)
        {
            GridColumn sutun = gorunum.Columns.AddVisible(alan, baslik);
            if (alan == nameof(AsistanKitapSatiri.Not))
            {
                sutun.ColumnEdit = cokSatirli;
                sutun.Width = 400;
            }
        }

        return liste;
    }

    private void IsleniyorGoster(SimpleButton dugme, LabelControl durum, bool isleniyor)
    {
        dugme.Enabled = !isleniyor;
        UseWaitCursor = isleniyor;
        if (isleniyor)
            durum.Text = "⏳ Yapay zeka düşünüyor...";
    }
}