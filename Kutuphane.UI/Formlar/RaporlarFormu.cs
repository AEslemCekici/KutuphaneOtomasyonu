using DevExpress.Data;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using Kutuphane.Business;

namespace Kutuphane.UI;

/// <summary>Hazır raporlar: listeleme, baskı önizleme, PDF ve Excel.</summary>
public class RaporlarFormu : XtraForm
{
    /// <summary>Bir raporun tanımı: adı, tarih aralığı isteyip istemediği, veriyi getiren metot ve sütunları.</summary>
    private sealed record RaporTanimi(
        string Ad,
        bool TarihAraligiVar,
        Func<DateTime, DateTime, object> VeriGetir,
        (string Alan, string Baslik)[] Sutunlar);

    private readonly RaporServisi _raporServisi = new();
    private readonly List<RaporTanimi> _raporlar;
    private readonly ListBoxControl _lstRaporlar = new() { Dock = DockStyle.Left, Width = 230 };
    private readonly PanelControl _ustPanel = new() { Dock = DockStyle.Top, Height = 52 };
    private readonly DateEdit _dtBaslangic = new();
    private readonly DateEdit _dtBitis = new();
    private readonly GridControl _liste = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;
    private string _raporBasligi = string.Empty;

    public RaporlarFormu()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Text = "Raporlar";

        _raporlar = RaporlariTanimla();

        _gorunum = new GridView(_liste);
        _liste.MainView = _gorunum;
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsBehavior.AutoPopulateColumns = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ColumnAutoWidth = true;
        _gorunum.OptionsView.ShowFooter = true;

        foreach (RaporTanimi rapor in _raporlar)
            _lstRaporlar.Items.Add(rapor.Ad);
        _lstRaporlar.SelectedIndexChanged += (s, e) => TarihAlanlariniAyarla();

        UstPaneliOlustur();

        Controls.Add(_ustPanel);
        Controls.Add(_lstRaporlar);
        Controls.Add(_liste);
        _liste.BringToFront();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _lstRaporlar.SelectedIndex = 0;
        RaporuGetir();
    }

    // ---------------- Rapor tanımları ----------------

    private List<RaporTanimi> RaporlariTanimla()
    {
        var oduncSutunlari = new[]
        {
            (nameof(OduncSatiri.Barkod), "Barkod"),
            (nameof(OduncSatiri.KitapAdi), "Kitap"),
            (nameof(OduncSatiri.UyeNo), "Üye No"),
            (nameof(OduncSatiri.UyeAdSoyad), "Üye"),
            (nameof(OduncSatiri.VerilisTarihi), "Veriliş"),
            (nameof(OduncSatiri.SonIadeTarihi), "Son İade"),
            (nameof(OduncSatiri.GecikmeGunu), "Gecikme (gün)")
        };

        return new List<RaporTanimi>
        {
            new("Ödünçteki kitaplar", false,
                (bas, bit) => new OduncServisi().AktifOduncler(),
                oduncSutunlari),

            new("Geciken kitaplar", false,
                (bas, bit) => new OduncServisi().AktifOduncler().Where(o => o.GeciktiMi).ToList(),
                oduncSutunlari),

            new("Ödünç geçmişi", true,
                (bas, bit) => _raporServisi.OduncGecmisi(bas, bit),
                new[]
                {
                    (nameof(OduncGecmisiSatiri.Barkod), "Barkod"),
                    (nameof(OduncGecmisiSatiri.KitapAdi), "Kitap"),
                    (nameof(OduncGecmisiSatiri.UyeAdSoyad), "Üye"),
                    (nameof(OduncGecmisiSatiri.VerilisTarihi), "Veriliş"),
                    (nameof(OduncGecmisiSatiri.SonIadeTarihi), "Son İade"),
                    (nameof(OduncGecmisiSatiri.IadeTarihi), "İade"),
                    (nameof(OduncGecmisiSatiri.VerenPersonel), "Veren Personel"),
                    (nameof(OduncGecmisiSatiri.Durum), "Durum")
                }),

            new("En çok okunan kitaplar", true,
                (bas, bit) => _raporServisi.KitapOkunmaSayilari(bas, bit),
                new[]
                {
                    (nameof(KitapIstatistigi.KitapAdi), "Kitap"),
                    (nameof(KitapIstatistigi.Yazarlar), "Yazar(lar)"),
                    (nameof(KitapIstatistigi.Kategori), "Kategori"),
                    (nameof(KitapIstatistigi.OduncSayisi), "Ödünç Sayısı")
                }),

            new("Üye okuma istatistikleri", true,
                (bas, bit) => _raporServisi.UyeIstatistikleri(bas, bit),
                new[]
                {
                    (nameof(UyeIstatistigi.UyeNo), "Üye No"),
                    (nameof(UyeIstatistigi.AdSoyad), "Üye"),
                    (nameof(UyeIstatistigi.UyeTipi), "Tip"),
                    (nameof(UyeIstatistigi.OduncSayisi), "Ödünç Sayısı"),
                    (nameof(UyeIstatistigi.GecikmeliIadeSayisi), "Gecikmeli")
                }),

            new("Ceza raporu", true,
                (bas, bit) => _raporServisi.CezaRaporu(bas, bit),
                new[]
                {
                    (nameof(CezaSatiri.UyeAdSoyad), "Üye"),
                    (nameof(CezaSatiri.Tur), "Tür"),
                    (nameof(CezaSatiri.KitapAdi), "Kitap"),
                    (nameof(CezaSatiri.Tutar), "Tutar (TL)"),
                    (nameof(CezaSatiri.Tarih), "Tarih"),
                    (nameof(CezaSatiri.OdendiMi), "Ödendi"),
                    (nameof(CezaSatiri.OdemeTarihi), "Ödeme Tarihi")
                })
        };
    }

    private RaporTanimi? SeciliRapor =>
        _lstRaporlar.SelectedIndex >= 0 ? _raporlar[_lstRaporlar.SelectedIndex] : null;

    // ---------------- Ekran düzeni ----------------

    private void UstPaneliOlustur()
    {
        _ustPanel.BorderStyle = BorderStyles.NoBorder;

        var lblBaslangic = new LabelControl { Text = "Başlangıç:", Location = new Point(12, 17) };
        _dtBaslangic.Location = new Point(80, 13);
        _dtBaslangic.Size = new Size(110, 24);
        _dtBaslangic.DateTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        var lblBitis = new LabelControl { Text = "Bitiş:", Location = new Point(202, 17) };
        _dtBitis.Location = new Point(240, 13);
        _dtBitis.Size = new Size(110, 24);
        _dtBitis.DateTime = DateTime.Today;

        SimpleButton Dugme(string metin, int x, int genislik, Action tiklama)
        {
            var dugme = new SimpleButton { Text = metin, Location = new Point(x, 10), Size = new Size(genislik, 30) };
            dugme.Click += (s, e) => tiklama();
            return dugme;
        }

        _ustPanel.Controls.AddRange(new Control[]
        {
            lblBaslangic, _dtBaslangic, lblBitis, _dtBitis,
            Dugme("Raporu Getir", 365, 115, RaporuGetir),
            Dugme("Baskı Önizleme", 488, 120, BaskiOnizleme),
            Dugme("PDF'e Aktar", 616, 105, PdfAktar),
            Dugme("Excel'e Aktar", 729, 110, ExcelAktar)
        });
    }

    private void TarihAlanlariniAyarla()
    {
        bool tarihVar = SeciliRapor?.TarihAraligiVar == true;
        _dtBaslangic.Enabled = tarihVar;
        _dtBitis.Enabled = tarihVar;
    }

    // ---------------- Rapor ----------------

    private void RaporuGetir()
    {
        if (SeciliRapor is not RaporTanimi rapor)
        {
            Mesaj.Uyari("Lütfen soldan bir rapor seçin.");
            return;
        }

        DateTime baslangic = _dtBaslangic.DateTime.Date;
        DateTime bitis = _dtBitis.DateTime.Date;
        if (rapor.TarihAraligiVar && baslangic > bitis)
        {
            Mesaj.Uyari("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
            return;
        }

        try
        {
            _gorunum.Columns.Clear();
            _liste.DataSource = rapor.VeriGetir(baslangic, bitis);

            foreach ((string alan, string baslik) in rapor.Sutunlar)
                SutunEkle(alan, baslik);

            // İlk sütunun altında kayıt sayısı
            if (_gorunum.Columns.Count > 0)
            {
                GridColumn ilk = _gorunum.Columns[0];
                ilk.Summary.Add(SummaryItemType.Count, ilk.FieldName, "{0} kayıt");
            }

            _raporBasligi = rapor.TarihAraligiVar
                ? $"{rapor.Ad} ({baslangic:dd.MM.yyyy} - {bitis:dd.MM.yyyy})"
                : $"{rapor.Ad} ({DateTime.Now:dd.MM.yyyy HH:mm})";
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void SutunEkle(string alan, string baslik)
    {
        GridColumn sutun = _gorunum.Columns.AddVisible(alan, baslik);

        if (sutun.ColumnType == typeof(DateTime) || sutun.ColumnType == typeof(DateTime?))
        {
            sutun.DisplayFormat.FormatType = FormatType.DateTime;
            sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
        }
        else if (sutun.ColumnType == typeof(decimal))
        {
            sutun.DisplayFormat.FormatType = FormatType.Numeric;
            sutun.DisplayFormat.FormatString = "n2";
            sutun.Summary.Add(SummaryItemType.Sum, alan, "Toplam: {0:n2}");
        }
    }

    private bool RaporHazirMi()
    {
        if (_liste.DataSource is not null && _gorunum.Columns.Count > 0)
            return true;

        Mesaj.Uyari("Önce bir rapor getirin.");
        return false;
    }

    // ---------------- Baskı ve dışa aktarma ----------------

    /// <summary>Başlık ve sayfa numarası eklenmiş baskı belgesi hazırlar.</summary>
    private PrintableComponentLink BaskiBelgesiOlustur()
    {
        var belge = new PrintableComponentLink(new PrintingSystem())
        {
            Component = _liste,
            Landscape = true
        };

        // Sayfanın en üstünde rapor başlığı
        belge.CreateReportHeaderArea += (s, e) =>
        {
            e.Graph.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            e.Graph.BackColor = Color.Transparent;
            e.Graph.DrawString(_raporBasligi, Color.Black,
            new RectangleF(0, 0, e.Graph.ClientPageSize.Width, 36), DevExpress.XtraPrinting.BorderSide.None);
        };

        // Sayfanın altında program adı, hazırlayan ve sayfa numarası
        var altBilgi = new PageFooterArea();
        altBilgi.Content.AddRange(new[]
        {
            "Kütüphane Otomasyonu",
            $"Hazırlayan: {Oturum.AktifPersonel?.AdSoyad}",
            "Sayfa [Page # of Pages #]"
        });
        belge.PageHeaderFooter = new PageHeaderFooter(new PageHeaderArea(), altBilgi);

        belge.CreateDocument();
        return belge;
    }

    private void BaskiOnizleme()
    {
        if (!RaporHazirMi())
            return;

        try
        {
            using PrintableComponentLink belge = BaskiBelgesiOlustur();
            belge.ShowRibbonPreviewDialog(UserLookAndFeel.Default);
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void PdfAktar()
    {
        if (!RaporHazirMi())
            return;

        string? dosya = DosyaSec("PDF dosyası (*.pdf)|*.pdf", ".pdf");
        if (dosya is null)
            return;

        try
        {
            using PrintableComponentLink belge = BaskiBelgesiOlustur();
            belge.PrintingSystem.ExportToPdf(dosya);
            DosyayiAcmayiSor(dosya);
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private void ExcelAktar()
    {
        if (!RaporHazirMi())
            return;

        string? dosya = DosyaSec("Excel dosyası (*.xlsx)|*.xlsx", ".xlsx");
        if (dosya is null)
            return;

        try
        {
            _liste.ExportToXlsx(dosya);
            DosyayiAcmayiSor(dosya);
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
    }

    private string? DosyaSec(string filtre, string uzanti)
    {
        using var dialog = new XtraSaveFileDialog
        {
            Filter = filtre,
            FileName = $"{SeciliRapor?.Ad} {DateTime.Now:yyyy-MM-dd}{uzanti}"
        };
        return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
    }

    private static void DosyayiAcmayiSor(string dosya)
    {
        if (Mesaj.Onay("Dosya kaydedildi. Şimdi açılsın mı?"))
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dosya) { UseShellExecute = true });
    }
}