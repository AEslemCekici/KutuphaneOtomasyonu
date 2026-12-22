using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class KitapDuzenlemeFormu : DuzenlemeFormuTabani<Kitap>
{
    private TextEdit _txtIsbn = null!;
    private TextEdit _txtAd = null!;
    private CheckedComboBoxEdit _cmbYazarlar = null!;
    private LookUpEdit _lkpKategori = null!;
    private LookUpEdit _lkpYayinevi = null!;
    private SpinEdit _spnBaskiNo = null!;
    private SpinEdit _spnBasimYili = null!;
    private SpinEdit _spnSayfa = null!;
    private ComboBoxEdit _cmbDil = null!;
    private SpinEdit _spnBedel = null!;
    private MemoEdit _txtAciklama = null!;

    public KitapDuzenlemeFormu(Kitap kayit, KitapServisi servis)
        : base(kayit, servis, "Kitap")
    {
        ClientSize = new Size(560, 640);
    }

    protected override void AlanlariOlustur()
    {
        _txtIsbn = MetinAlani("ISBN *", 17);
        _txtAd = MetinAlani("Kitap adı *", 250);

        // Birden çok yazar seçilebilen işaretli liste
        _cmbYazarlar = new CheckedComboBoxEdit();
        foreach (Yazar yazar in new YazarServisi().Listele())
            _cmbYazarlar.Properties.Items.Add(yazar.Id, yazar.AdSoyad);
        Yerlesim.Root.AddItem("Yazar(lar) *", _cmbYazarlar);

        _lkpKategori = SecimAlani("Kategori *", new KategoriServisi().Listele());
        _lkpYayinevi = SecimAlani("Yayınevi *", new YayineviServisi().Listele());

        _spnBaskiNo = SayiAlani("Baskı no", 1, 999);
        _spnBasimYili = SayiAlani("Basım yılı *", 1450, DateTime.Now.Year);
        _spnSayfa = SayiAlani("Sayfa sayısı *", 1, 20000);

        _cmbDil = new ComboBoxEdit();
        foreach (string dil in new[] { "Türkçe", "İngilizce", "Almanca", "Fransızca", "Rusça", "Arapça" })
            _cmbDil.Properties.Items.Add(dil);
        Yerlesim.Root.AddItem("Dil", _cmbDil);

        _spnBedel = SayiAlani("Bedel (TL)", 0, 100000);
        _spnBedel.Properties.IsFloatValue = true;
        _spnBedel.Properties.Increment = 10;

        _txtAciklama = CokSatirliAlan("Açıklama", 2000);
    }

    protected override void KayittanDoldur()
    {
        _txtIsbn.Text = Kayit.ISBN;
        _txtAd.Text = Kayit.Ad;

        HashSet<int> seciliYazarlar = Kayit.Yazarlar.Select(y => y.Id).ToHashSet();
        foreach (CheckedListBoxItem oge in _cmbYazarlar.Properties.Items)
            oge.CheckState = seciliYazarlar.Contains((int)oge.Value) ? CheckState.Checked : CheckState.Unchecked;
        _cmbYazarlar.RefreshEditValue();

        _lkpKategori.EditValue = YeniKayitMi ? null : (object)Kayit.KategoriId;
        _lkpYayinevi.EditValue = YeniKayitMi ? null : (object)Kayit.YayineviId;
        _spnBaskiNo.Value = Kayit.BaskiNo;
        _spnBasimYili.Value = YeniKayitMi ? DateTime.Now.Year : Kayit.BasimYili;
        _spnSayfa.Value = YeniKayitMi ? 1 : Kayit.SayfaSayisi;
        _cmbDil.Text = Kayit.Dil;
        _spnBedel.Value = Kayit.Bedel;
        _txtAciklama.Text = Kayit.Aciklama;
    }

    protected override void KaydaAktar()
    {
        Kayit.ISBN = _txtIsbn.Text;
        Kayit.Ad = _txtAd.Text;

        // İşaretli yazarlar (servis sadece Id'lerini kullanır)
        Kayit.Yazarlar = _cmbYazarlar.Properties.Items
            .Cast<CheckedListBoxItem>()
            .Where(o => o.CheckState == CheckState.Checked)
            .Select(o => new Yazar { Id = (int)o.Value, Ad = o.Description })
            .ToList();

        Kayit.KategoriId = _lkpKategori.EditValue is int kategoriId ? kategoriId : 0;
        Kayit.YayineviId = _lkpYayinevi.EditValue is int yayineviId ? yayineviId : 0;
        Kayit.BaskiNo = (int)_spnBaskiNo.Value;
        Kayit.BasimYili = (int)_spnBasimYili.Value;
        Kayit.SayfaSayisi = (int)_spnSayfa.Value;
        Kayit.Dil = string.IsNullOrWhiteSpace(_cmbDil.Text) ? "Türkçe" : _cmbDil.Text.Trim();
        Kayit.Bedel = _spnBedel.Value;
        Kayit.Aciklama = BossaNull(_txtAciklama.Text);
    }

    // ---- Yardımcılar ----

    /// <summary>Listeden seçim yapılan kutu: ekranda Ad görünür, arka planda Id saklanır.</summary>
    private LookUpEdit SecimAlani(string baslik, object kaynak)
    {
        var secim = new LookUpEdit();
        secim.Properties.DataSource = kaynak;
        secim.Properties.ValueMember = "Id";
        secim.Properties.DisplayMember = "Ad";
        secim.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Ad"));
        secim.Properties.ShowHeader = false;
        secim.Properties.NullText = "Seçiniz...";
        Yerlesim.Root.AddItem(baslik, secim);
        return secim;
    }

    /// <summary>Alt ve üst sınırı olan sayı kutusu.</summary>
    private SpinEdit SayiAlani(string baslik, decimal enAz, decimal enCok)
    {
        var sayi = new SpinEdit();
        sayi.Properties.MinValue = enAz;
        sayi.Properties.MaxValue = enCok;
        sayi.Properties.IsFloatValue = false;
        sayi.Value = enAz;
        Yerlesim.Root.AddItem(baslik, sayi);
        return sayi;
    }
}