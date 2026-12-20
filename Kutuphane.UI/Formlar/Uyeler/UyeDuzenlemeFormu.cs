using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class UyeDuzenlemeFormu : DuzenlemeFormuTabani<Uye>
{
    private const int Ogrenci = 0;
    private const int Akademisyen = 1;
    private const int DisUyeTipi = 2;

    private ComboBoxEdit _cmbTip = null!;
    private TextEdit _txtUyeNo = null!;
    private TextEdit _txtAd = null!;
    private TextEdit _txtSoyad = null!;
    private TextEdit _txtTelefon = null!;
    private TextEdit _txtEposta = null!;
    private TextEdit _txtOgrenciNo = null!;
    private ComboBoxEdit _cmbUnvan = null!;
    private TextEdit _txtBolum = null!;
    private MemoEdit _txtAdres = null!;

    public UyeDuzenlemeFormu(Uye kayit, UyeServisi servis)
        : base(kayit, servis, "Üye")
    {
        ClientSize = new Size(500, 430);
    }

    protected override void AlanlariOlustur()
    {
        // Üye tipi: yalnızca yeni kayıtta seçilebilir
        _cmbTip = new ComboBoxEdit();
        foreach (string tip in new[] { "Öğrenci", "Akademisyen", "Dış Üye" })
            _cmbTip.Properties.Items.Add(tip);
        _cmbTip.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _cmbTip.Properties.ReadOnly = !YeniKayitMi;
        _cmbTip.SelectedIndexChanged += (s, e) => AlanlariTipeGoreGoster();
        Yerlesim.Root.AddItem("Üye tipi *", _cmbTip);

        _txtUyeNo = MetinAlani("Üye no", 20);
        _txtUyeNo.Properties.ReadOnly = true;

        _txtAd = MetinAlani("Ad *", 50);
        _txtSoyad = MetinAlani("Soyad *", 50);
        _txtTelefon = MetinAlani("Telefon *", 20);
        _txtEposta = MetinAlani("E-posta", 100);

        // Tipe özel alanlar
        _txtOgrenciNo = MetinAlani("Öğrenci no *", 20);

        _cmbUnvan = new ComboBoxEdit();
        foreach (string unvan in new[] { "Prof. Dr.", "Doç. Dr.", "Dr. Öğr. Üyesi", "Öğr. Gör.", "Arş. Gör." })
            _cmbUnvan.Properties.Items.Add(unvan);
        _cmbUnvan.Properties.MaxLength = 30;
        Yerlesim.Root.AddItem("Unvan *", _cmbUnvan);

        _txtBolum = MetinAlani("Bölüm *", 100);
        _txtAdres = CokSatirliAlan("Adres *", 250, 60);
    }

    protected override void KayittanDoldur()
    {
        _cmbTip.SelectedIndex = Kayit switch
        {
            AkademisyenUye => Akademisyen,
            DisUye => DisUyeTipi,
            _ => Ogrenci
        };
        AlanlariTipeGoreGoster();

        _txtUyeNo.Text = YeniKayitMi ? "(otomatik verilecek)" : Kayit.UyeNo;
        _txtAd.Text = Kayit.Ad;
        _txtSoyad.Text = Kayit.Soyad;
        _txtTelefon.Text = Kayit.Telefon;
        _txtEposta.Text = Kayit.Eposta;

        switch (Kayit)
        {
            case OgrenciUye ogrenci:
                _txtOgrenciNo.Text = ogrenci.OgrenciNo;
                _txtBolum.Text = ogrenci.Bolum;
                break;
            case AkademisyenUye akademisyen:
                _cmbUnvan.Text = akademisyen.Unvan;
                _txtBolum.Text = akademisyen.Bolum;
                break;
            case DisUye disUye:
                _txtAdres.Text = disUye.Adres;
                break;
        }
    }

    protected override void KaydaAktar()
    {
        // Yeni kayıtta, seçilen tipe uygun nesne oluşturulur.
        if (YeniKayitMi)
        {
            Kayit = _cmbTip.SelectedIndex switch
            {
                Akademisyen => new AkademisyenUye(),
                DisUyeTipi => new DisUye(),
                _ => new OgrenciUye()
            };
        }

        Kayit.Ad = _txtAd.Text;
        Kayit.Soyad = _txtSoyad.Text;
        Kayit.Telefon = _txtTelefon.Text;
        Kayit.Eposta = BossaNull(_txtEposta.Text);

        switch (Kayit)
        {
            case OgrenciUye ogrenci:
                ogrenci.OgrenciNo = _txtOgrenciNo.Text.Trim();
                ogrenci.Bolum = _txtBolum.Text.Trim();
                break;
            case AkademisyenUye akademisyen:
                akademisyen.Unvan = _cmbUnvan.Text.Trim();
                akademisyen.Bolum = _txtBolum.Text.Trim();
                break;
            case DisUye disUye:
                disUye.Adres = _txtAdres.Text.Trim();
                break;
        }
    }

    /// <summary>Seçilen üye tipine göre ilgili alanları gösterir, diğerlerini gizler.</summary>
    private void AlanlariTipeGoreGoster()
    {
        int tip = _cmbTip.SelectedIndex;
        Goster(_txtOgrenciNo, tip == Ogrenci);
        Goster(_cmbUnvan, tip == Akademisyen);
        Goster(_txtBolum, tip == Ogrenci || tip == Akademisyen);
        Goster(_txtAdres, tip == DisUyeTipi);
    }

    private void Goster(Control alan, bool gorunsun)
    {
        LayoutControlItem? oge = Yerlesim.GetItemByControl(alan);
        if (oge is not null)
            oge.Visibility = gorunsun ? LayoutVisibility.Always : LayoutVisibility.Never;
    }
}