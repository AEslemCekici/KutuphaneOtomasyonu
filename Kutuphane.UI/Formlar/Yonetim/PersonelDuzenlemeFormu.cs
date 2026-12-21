using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Kutuphane.Business;
using Kutuphane.Entities;

namespace Kutuphane.UI;

public class PersonelDuzenlemeFormu : DuzenlemeFormuTabani<Personel>
{
    private readonly PersonelServisi _servis;

    private TextEdit _txtAd = null!;
    private TextEdit _txtSoyad = null!;
    private TextEdit _txtTelefon = null!;
    private TextEdit _txtEposta = null!;
    private TextEdit _txtKullaniciAdi = null!;
    private ComboBoxEdit _cmbRol = null!;
    private TextEdit _txtSifre = null!;
    private TextEdit _txtSifreTekrar = null!;

    public PersonelDuzenlemeFormu(Personel kayit, PersonelServisi servis)
        : base(kayit, servis, "Personel")
    {
        _servis = servis;
        ClientSize = new Size(480, 380);
    }

    protected override void AlanlariOlustur()
    {
        _txtAd = MetinAlani("Ad *", 50);
        _txtSoyad = MetinAlani("Soyad *", 50);
        _txtTelefon = MetinAlani("Telefon *", 20);
        _txtEposta = MetinAlani("E-posta", 100);
        _txtKullaniciAdi = MetinAlani("Kullanıcı adı *", 50);

        _cmbRol = new ComboBoxEdit();
        _cmbRol.Properties.Items.Add("Yönetici");
        _cmbRol.Properties.Items.Add("Görevli");
        _cmbRol.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        Yerlesim.Root.AddItem("Rol *", _cmbRol);

        _txtSifre = MetinAlani(YeniKayitMi ? "Şifre *" : "Yeni şifre (boşsa değişmez)", 50);
        _txtSifre.Properties.UseSystemPasswordChar = true;
        _txtSifreTekrar = MetinAlani("Şifre (tekrar)", 50);
        _txtSifreTekrar.Properties.UseSystemPasswordChar = true;
    }

    protected override void KayittanDoldur()
    {
        _txtAd.Text = Kayit.Ad;
        _txtSoyad.Text = Kayit.Soyad;
        _txtTelefon.Text = Kayit.Telefon;
        _txtEposta.Text = Kayit.Eposta;
        _txtKullaniciAdi.Text = Kayit.KullaniciAdi;
        _cmbRol.SelectedIndex = Kayit.Rol == PersonelRol.Yonetici ? 0 : 1;
    }

    protected override void KaydaAktar()
    {
        Kayit.Ad = _txtAd.Text;
        Kayit.Soyad = _txtSoyad.Text;
        Kayit.Telefon = _txtTelefon.Text;
        Kayit.Eposta = BossaNull(_txtEposta.Text);
        Kayit.KullaniciAdi = _txtKullaniciAdi.Text.Trim();
        Kayit.Rol = _cmbRol.SelectedIndex == 0 ? PersonelRol.Yonetici : PersonelRol.Gorevli;

        // Yeni personelde şifre zorunlu; var olanda yalnızca doldurulursa değişir.
        string sifre = _txtSifre.Text;
        if (YeniKayitMi || sifre.Length > 0)
        {
            if (sifre != _txtSifreTekrar.Text)
                throw new ArgumentException("Girilen şifreler birbiriyle aynı değil.");

            _servis.SifreBelirle(Kayit, sifre);
        }
    }
}