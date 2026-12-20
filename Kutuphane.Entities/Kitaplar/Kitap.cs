namespace Kutuphane.Entities;

/// <summary>
/// Bir kitabın belirli bir baskısı. Farklı baskılar (farklı ISBN) ayrı kayıttır;
/// aynı baskının fiziksel nüshaları KitapKopyasi olarak tutulur.
/// </summary>
public class Kitap : BaseEntity, IPasifeAlinabilir
{
    private string _isbn = string.Empty;
    private string _ad = string.Empty;
    private int _baskiNo = 1;
    private int _basimYili;
    private int _sayfaSayisi;
    private decimal _bedel;

    /// <summary>Sadece rakamlar saklanır; 10 veya 13 hane olmalıdır.</summary>
    public string ISBN
    {
        get => _isbn;
        set
        {
            string rakamlar = new string((value ?? string.Empty).Where(char.IsDigit).ToArray());
            if (rakamlar.Length != 10 && rakamlar.Length != 13)
                throw new ArgumentException("ISBN 10 veya 13 haneli olmalıdır.");
            _isbn = rakamlar;
        }
    }

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Kitap adı boş bırakılamaz.");
            _ad = value.Trim();
        }
    }

    public int BaskiNo
    {
        get => _baskiNo;
        set
        {
            if (value < 1)
                throw new ArgumentException("Baskı numarası en az 1 olmalıdır.");
            _baskiNo = value;
        }
    }

    public int BasimYili
    {
        get => _basimYili;
        set
        {
            if (value < 1450 || value > DateTime.Now.Year)
                throw new ArgumentException($"Basım yılı 1450 ile {DateTime.Now.Year} arasında olmalıdır.");
            _basimYili = value;
        }
    }

    public int SayfaSayisi
    {
        get => _sayfaSayisi;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Sayfa sayısı 0'dan büyük olmalıdır.");
            _sayfaSayisi = value;
        }
    }

    /// <summary>Kayıp veya hasar durumunda üyeye yazılacak ceza tutarı.</summary>
    public decimal Bedel
    {
        get => _bedel;
        set
        {
            if (value < 0)
                throw new ArgumentException("Bedel negatif olamaz.");
            _bedel = value;
        }
    }

    public string Dil { get; set; } = "Türkçe";
    public string? Aciklama { get; set; }
    public byte[]? KapakResmi { get; set; }
    public bool AktifMi { get; set; } = true;

    // İlişkiler
    public int KategoriId { get; set; }
    public Kategori Kategori { get; set; } = null!;

    public int YayineviId { get; set; }
    public Yayinevi Yayinevi { get; set; } = null!;

    public ICollection<Yazar> Yazarlar { get; set; } = new List<Yazar>();
    public ICollection<KitapKopyasi> Kopyalar { get; set; } = new List<KitapKopyasi>();
    public ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();

    // Hesaplanan bilgiler (veritabanında tutulmaz)
    public string YazarlarMetni => string.Join(", ", Yazarlar.Select(y => y.AdSoyad));
    public int RaftakiKopyaSayisi => Kopyalar.Count(k => k.Durum == KopyaDurumu.Rafta);
    public int ToplamKopyaSayisi => Kopyalar.Count(k => k.Durum != KopyaDurumu.Kayip);
}