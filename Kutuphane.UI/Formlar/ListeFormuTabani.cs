using System.Diagnostics;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

/// <summary>
/// Liste ekranlarının ortak atası: kayıt listesi, arama, ekleme, düzenleme,
/// silme ve Excel'e aktarma burada bir kez yazılır.
/// </summary>
public abstract class ListeFormuTabani<T> : XtraForm where T : BaseEntity
{
    private readonly GridControl _liste = new() { Dock = DockStyle.Fill };
    private readonly PanelControl _ustPanel = new() { Dock = DockStyle.Top, Height = 48 };
    private int _sonrakiDugmeX = 8;

    protected GridView Gorunum { get; }

    protected ListeFormuTabani(string baslik)
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = baslik;

        Gorunum = new GridView(_liste);
        _liste.MainView = Gorunum;
        GorunumuAyarla();

        _ustPanel.BorderStyle = BorderStyles.NoBorder;
        DugmeEkle("Yeni", (s, e) => YeniKayit());
        DugmeEkle("Düzenle", (s, e) => SeciliyiDuzenle());
        DugmeEkle("Sil", (s, e) => SeciliyiSil());
        DugmeEkle("Yenile", (s, e) => Yenile());
        DugmeEkle("Excel'e Aktar", (s, e) => ExceleAktar());

        Controls.Add(_ustPanel);
        Controls.Add(_liste);
        _liste.BringToFront();
    }

    // ---- Alt sınıfların yazacağı kısımlar ----

    protected abstract KayitServisi<T> Servis { get; }

    /// <summary>Listede görünecek sütunları ekler.</summary>
    protected abstract void SutunlariOlustur();

    /// <summary>"Yeni" düğmesine basılınca oluşturulacak boş kayıt.</summary>
    protected abstract T YeniKayitOlustur();

    /// <summary>Kaydı düzenleyecek pencere.</summary>
    protected abstract XtraForm DuzenlemeFormuOlustur(T kayit);

    /// <summary>Silme onayında gösterilecek kısa açıklama (ör. kitap adı).</summary>
    protected abstract string KayitAdi(T kayit);

    // ---- Ortak davranış ----

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        SutunlariOlustur();
        Yenile();
    }

    private void GorunumuAyarla()
    {
        Gorunum.OptionsBehavior.Editable = false;
        Gorunum.OptionsBehavior.AutoPopulateColumns = false;
        Gorunum.OptionsView.ShowGroupPanel = false;
        Gorunum.OptionsView.ColumnAutoWidth = true;
        Gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        Gorunum.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        Gorunum.OptionsFind.AlwaysVisible = true;
        Gorunum.OptionsFind.FindNullPrompt = "Listede ara...";

        // Satıra çift tıklayınca düzenleme açılır.
        Gorunum.RowClick += (s, e) =>
        {
            if (e.Clicks == 2)
                SeciliyiDuzenle();
        };
    }

    protected void DugmeEkle(string metin, EventHandler tiklama)
    {
        var dugme = new SimpleButton
        {
            Text = metin,
            Location = new Point(_sonrakiDugmeX, 9),
            Size = new Size(110, 30)
        };
        dugme.Click += tiklama;
        _ustPanel.Controls.Add(dugme);
        _sonrakiDugmeX += 118;
    }

    protected GridColumn SutunEkle(string alanAdi, string baslik) =>
        Gorunum.Columns.AddVisible(alanAdi, baslik);

    protected GridColumn TarihSutunuEkle(string alanAdi, string baslik)
    {
        GridColumn sutun = SutunEkle(alanAdi, baslik);
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
        return sutun;
    }

    protected T? SeciliKayit => Gorunum.GetFocusedRow() as T;

    protected void Yenile()
    {
        try
        {
            _liste.DataSource = Servis.Listele();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void YeniKayit()
    {
        using XtraForm form = DuzenlemeFormuOlustur(YeniKayitOlustur());
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void SeciliyiDuzenle()
    {
        if (SeciliKayit is not T secili)
        {
            Mesaj.Uyari("Lütfen listeden bir kayıt seçin.");
            return;
        }

        try
        {
            // Başka biri değiştirmiş olabilir; kaydın güncel halini veritabanından al.
            T? guncel = Servis.Getir(secili.Id);
            if (guncel is null)
            {
                Mesaj.Uyari("Kayıt bulunamadı. Liste yenileniyor.");
                Yenile();
                return;
            }

            using XtraForm form = DuzenlemeFormuOlustur(guncel);
            if (form.ShowDialog(this) == DialogResult.OK)
                Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void SeciliyiSil()
    {
        if (SeciliKayit is not T secili)
        {
            Mesaj.Uyari("Lütfen listeden bir kayıt seçin.");
            return;
        }

        string not = typeof(IPasifeAlinabilir).IsAssignableFrom(typeof(T))
            ? "\n\n(Kayıt pasife alınır; geçmiş işlemler korunur.)"
            : string.Empty;

        if (!Mesaj.Onay($"'{KayitAdi(secili)}' silinsin mi?{not}"))
            return;

        try
        {
            Servis.Sil(secili.Id);
            Yenile();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void ExceleAktar()
    {
        using var dialog = new XtraSaveFileDialog
        {
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"{Text} {DateTime.Now:yyyy-MM-dd}.xlsx"
        };
        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            _liste.ExportToXlsx(dialog.FileName);
            if (Mesaj.Onay("Dosya kaydedildi. Şimdi açılsın mı?"))
                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }
}