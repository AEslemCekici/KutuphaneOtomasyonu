using DevExpress.XtraEditors;
using Kutuphane.Business;

namespace Kutuphane.UI;

/// <summary>Program açılışında personelin giriş yaptığı ekran.</summary>
public class GirisFormu : XtraForm
{
    private readonly TextEdit _txtKullaniciAdi = new();
    private readonly TextEdit _txtSifre = new();
    private readonly SimpleButton _btnGiris = new();
    private readonly SimpleButton _btnCikis = new();
    private readonly OturumServisi _oturumServisi = new();

    public GirisFormu()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Text = "Kütüphane Otomasyonu - Giriş";
        IconOptions.SvgImage = Simgeler.Bul("book", "bo_product");
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(380, 255);

        var lblBaslik = new LabelControl { Text = "Kütüphane Otomasyonu", Location = new Point(30, 20) };
        lblBaslik.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblBaslik.Appearance.Options.UseFont = true;

        var lblAciklama = new LabelControl { Text = "Devam etmek için giriş yapın", Location = new Point(30, 55) };

        var lblKullaniciAdi = new LabelControl { Text = "Kullanıcı adı", Location = new Point(30, 90) };
        _txtKullaniciAdi.Location = new Point(30, 110);
        _txtKullaniciAdi.Size = new Size(320, 24);

        var lblSifre = new LabelControl { Text = "Şifre", Location = new Point(30, 145) };
        _txtSifre.Location = new Point(30, 165);
        _txtSifre.Size = new Size(320, 24);
        _txtSifre.Properties.UseSystemPasswordChar = true;

        _btnGiris.Text = "Giriş";
        _btnGiris.Location = new Point(170, 208);
        _btnGiris.Size = new Size(85, 30);
        _btnGiris.Click += BtnGiris_Click;

        _btnCikis.Text = "Çıkış";
        _btnCikis.Location = new Point(265, 208);
        _btnCikis.Size = new Size(85, 30);
        _btnCikis.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

        AcceptButton = _btnGiris;   // Enter tuşu
        CancelButton = _btnCikis;   // Esc tuşu

        Controls.AddRange(new Control[]
        {
            lblBaslik, lblAciklama, lblKullaniciAdi, _txtKullaniciAdi,
            lblSifre, _txtSifre, _btnGiris, _btnCikis
        });
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            _oturumServisi.GirisYap(_txtKullaniciAdi.Text, _txtSifre.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (IsKuraliException ex)
        {
            Mesaj.Uyari(ex.Message);
            _txtSifre.Text = string.Empty;
            _txtSifre.Focus();
        }
        catch (Exception ex)
        {
            Mesaj.HataGoster(ex);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }
}