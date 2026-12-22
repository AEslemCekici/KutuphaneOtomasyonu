using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Docking2010;
using DevExpress.XtraBars.Docking2010.Views.Tabbed;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using Kutuphane.Business;

namespace Kutuphane.UI;

/// <summary>Ribbon menülü, ekranları sekme olarak açan ana pencere.</summary>
public class AnaForm : RibbonForm
{
    private readonly RibbonControl _ribbon = new();
    private readonly RibbonStatusBar _durumCubugu = new();
    private readonly DocumentManager _belgeYoneticisi = new();
    private readonly RibbonPage _yonetimSayfasi = new("Yönetim");

    /// <summary>Kullanıcı "Çıkış Yap" dediyse true olur; Program giriş ekranına döner.</summary>
    public bool OturumKapatildi { get; private set; }

    public AnaForm()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Text = "Kütüphane Otomasyonu";
        IconOptions.SvgImage = Simgeler.Bul("book", "bo_product");
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1000, 650);
        IsMdiContainer = true;

        RibbonuOlustur();
        DurumCubugunuOlustur();

        Controls.Add(_durumCubugu);
        Controls.Add(_ribbon);
        Ribbon = _ribbon;
        StatusBar = _durumCubugu;

        // Ekranlar sekme olarak açılır.
        _belgeYoneticisi.MdiParent = this;
        _belgeYoneticisi.View = new TabbedView();

        // Yönetim sayfası sadece yöneticiye görünür.
        _yonetimSayfasi.Visible = Oturum.YoneticiMi;

        FormClosing += AnaForm_FormClosing;
        Shown += (s, e) => EkranAc<AnaSayfaFormu>();
    }

    // ---------------- Ribbon menü ----------------

    private void RibbonuOlustur()
    {
        _ribbon.ShowApplicationButton = DefaultBoolean.False;
        _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;

        // Kütüphane sayfası
        var kutuphaneSayfasi = new RibbonPage("Kütüphane");

        var grpKitap = new RibbonPageGroup("Kitap İşlemleri");
        grpKitap.ItemLinks.Add(Dugme("Kitaplar", (s, e) => EkranAc<KitapListeFormu>()));
        grpKitap.ItemLinks.Add(Dugme("Kategoriler", (s, e) => EkranAc<KategoriListeFormu>()));
        grpKitap.ItemLinks.Add(Dugme("Yazarlar", (s, e) => EkranAc<YazarListeFormu>()));
        grpKitap.ItemLinks.Add(Dugme("Yayınevleri", (s, e) => EkranAc<YayineviListeFormu>()));

        var grpUye = new RibbonPageGroup("Üye İşlemleri");
        grpUye.ItemLinks.Add(Dugme("Üyeler", (s, e) => EkranAc<UyeListeFormu>()));

        kutuphaneSayfasi.Groups.Add(grpKitap);
        kutuphaneSayfasi.Groups.Add(grpUye);

        // İşlemler sayfası
        var islemlerSayfasi = new RibbonPage("İşlemler");

        var grpOdunc = new RibbonPageGroup("Ödünç");
        grpOdunc.ItemLinks.Add(Dugme("Ödünç Ver", (s, e) => EkranAc<OduncVerFormu>()));
        grpOdunc.ItemLinks.Add(Dugme("İade Al / Uzat", (s, e) => EkranAc<IadeFormu>()));

        var grpTakip = new RibbonPageGroup("Takip");
        grpTakip.ItemLinks.Add(Dugme("Rezervasyonlar", (s, e) => EkranAc<RezervasyonFormu>()));
        grpTakip.ItemLinks.Add(Dugme("Cezalar", (s, e) => EkranAc<CezaFormu>()));

        islemlerSayfasi.Groups.Add(grpOdunc);
        islemlerSayfasi.Groups.Add(grpTakip);

        // Raporlar sayfası
        var raporlarSayfasi = new RibbonPage("Raporlar ve Asistan");

        var grpRapor = new RibbonPageGroup("Raporlar");
        grpRapor.ItemLinks.Add(Dugme("Ana Sayfa", (s, e) => EkranAc<AnaSayfaFormu>()));
        grpRapor.ItemLinks.Add(Dugme("Raporlar", (s, e) => EkranAc<RaporlarFormu>()));

        var grpAsistan = new RibbonPageGroup("Yapay Zeka");
        grpAsistan.ItemLinks.Add(Dugme("Kitap Asistanı", (s, e) => EkranAc<KitapAsistaniFormu>()));

        raporlarSayfasi.Groups.Add(grpRapor);
        raporlarSayfasi.Groups.Add(grpAsistan);

        // Yönetim sayfası (sadece yönetici)
        var grpYonetim = new RibbonPageGroup("Sistem");
        grpYonetim.ItemLinks.Add(Dugme("Personel", (s, e) => EkranAc<PersonelListeFormu>()));
        grpYonetim.ItemLinks.Add(Dugme("Ayarlar", (s, e) => EkranAc<AyarFormu>()));
        _yonetimSayfasi.Groups.Add(grpYonetim);

        _ribbon.Pages.Add(kutuphaneSayfasi);
        _ribbon.Pages.Add(islemlerSayfasi);
        _ribbon.Pages.Add(raporlarSayfasi);
        _ribbon.Pages.Add(_yonetimSayfasi);

        // Sağ üstte "Çıkış Yap"
        _ribbon.PageHeaderItemLinks.Add(Dugme("Çıkış Yap", CikisYap_Click, buyuk: false));
    }

    /// <summary>Düğme adı → simge için denenecek anahtar kelimeler (sırayla).</summary>
    private static readonly Dictionary<string, string[]> DugmeSimgeleri = new()
    {
        ["Kitaplar"] = new[] { "book", "bo_product" },
        ["Kategoriler"] = new[] { "bo_category", "category", "tag" },
        ["Yazarlar"] = new[] { "bo_employee", "employee", "user" },
        ["Yayınevleri"] = new[] { "bo_organization", "organization", "building" },
        ["Üyeler"] = new[] { "bo_customer", "bo_contact", "customer", "contact" },
        ["Ödünç Ver"] = new[] { "export", "next", "send" },
        ["İade Al / Uzat"] = new[] { "import", "undo", "back" },
        ["Rezervasyonlar"] = new[] { "bo_appointment", "calendar", "schedule" },
        ["Cezalar"] = new[] { "bo_sale", "money", "currency", "price" },
        ["Ana Sayfa"] = new[] { "home", "dashboard" },
        ["Raporlar"] = new[] { "bo_report", "report", "print" },
        ["Kitap Asistanı"] = new[] { "idea", "lightbulb", "chat" },
        ["Personel"] = new[] { "bo_user", "employee", "user" },
        ["Ayarlar"] = new[] { "properties", "customization", "settings" },
        ["Çıkış Yap"] = new[] { "close", "exit", "logout" }
    };

    private BarButtonItem Dugme(string baslik, ItemClickEventHandler tiklama, bool buyuk = true)
    {
        var dugme = new BarButtonItem { Caption = baslik };
        if (buyuk)
            dugme.RibbonStyle = RibbonItemStyles.Large;

        if (DugmeSimgeleri.TryGetValue(baslik, out string[]? kelimeler))
            dugme.ImageOptions.SvgImage = Simgeler.Bul(kelimeler);

        dugme.ItemClick += tiklama;
        _ribbon.Items.Add(dugme);
        return dugme;
    }

    // ---------------- Durum çubuğu ----------------

    private void DurumCubugunuOlustur()
    {
        _durumCubugu.Ribbon = _ribbon;

        string rol = Oturum.YoneticiMi ? "Yönetici" : "Görevli";
        var kullanici = new BarStaticItem { Caption = $"Kullanıcı: {Oturum.AktifPersonel?.AdSoyad} ({rol})" };
        var tarih = new BarStaticItem
        {
            Caption = DateTime.Now.ToString("dd MMMM yyyy, dddd"),
            Alignment = BarItemLinkAlignment.Right
        };

        _ribbon.Items.Add(kullanici);
        _ribbon.Items.Add(tarih);
        _durumCubugu.ItemLinks.Add(kullanici);
        _durumCubugu.ItemLinks.Add(tarih);
    }

    // ---------------- Ekran açma ----------------

    /// <summary>
    /// İstenen ekranı sekme olarak açar; zaten açıksa yenisini açmaz, o sekmeye geçer.
    /// </summary>
    public void EkranAc<TForm>() where TForm : XtraForm, new()
    {
        TForm? acikEkran = MdiChildren.OfType<TForm>().FirstOrDefault();
        if (acikEkran is not null)
        {
            _belgeYoneticisi.View.ActivateDocument(acikEkran);
            return;
        }

        var ekran = new TForm { MdiParent = this };
        ekran.Show();
    }

    private static void Yakinda(string ekranAdi) =>
        Mesaj.Bilgi($"'{ekranAdi}' ekranı sonraki adımlarda eklenecek.");

    // ---------------- Çıkış ----------------

    private void CikisYap_Click(object? sender, ItemClickEventArgs e)
    {
        if (!Mesaj.Onay("Oturumu kapatmak istiyor musunuz?"))
            return;

        new OturumServisi().CikisYap();
        OturumKapatildi = true;
        Close();
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        // "Çıkış Yap" ile kapanıyorsa tekrar sorma.
        if (OturumKapatildi)
            return;

        if (!Mesaj.Onay("Programdan çıkmak istiyor musunuz?"))
            e.Cancel = true;
    }
}