using System.Net.Mail;

namespace Kutuphane.Entities;

/// <summary>
/// Üye ve personelin ortak özelliklerini taşıyan soyut sınıf.
/// </summary>
public abstract class Kisi : BaseEntity
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _telefon = string.Empty;
    private string? _eposta;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ad boş bırakılamaz.");
            _ad = value.Trim();
        }
    }

    public string Soyad
    {
        get => _soyad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Soyad boş bırakılamaz.");
            _soyad = value.Trim();
        }
    }

    /// <summary>Sadece rakamlar saklanır (ör. 05321234567).</summary>
    public string Telefon
    {
        get => _telefon;
        set
        {
            string rakamlar = new string((value ?? string.Empty).Where(char.IsDigit).ToArray());
            if (rakamlar.Length < 10 || rakamlar.Length > 11)
                throw new ArgumentException("Telefon numarası 10 veya 11 haneli olmalıdır.");
            _telefon = rakamlar;
        }
    }

    /// <summary>İsteğe bağlı; girilirse geçerli bir e-posta olmalıdır.</summary>
    public string? Eposta
    {
        get => _eposta;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _eposta = null;
                return;
            }
            if (!MailAddress.TryCreate(value.Trim(), out _))
                throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
            _eposta = value.Trim();
        }
    }

    /// <summary>Veritabanında tutulmaz; ad ve soyaddan hesaplanır.</summary>
    public string AdSoyad => $"{Ad} {Soyad}";
}