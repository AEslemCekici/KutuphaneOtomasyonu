namespace Kutuphane.Entities;

/// <summary>Bir kitabın barkodlu fiziksel nüshası.</summary>
public class KitapKopyasi : BaseEntity
{
    private string _barkod = string.Empty;

    public string Barkod
    {
        get => _barkod;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Barkod boş bırakılamaz.");
            _barkod = value.Trim().ToUpperInvariant();
        }
    }

    /// <summary>Ör. "A-3-2" = A blok, 3. raf, 2. sıra.</summary>
    public string? RafKonumu { get; set; }
    public KopyaDurumu Durum { get; set; } = KopyaDurumu.Rafta;

    public int KitapId { get; set; }
    public Kitap Kitap { get; set; } = null!;

    public ICollection<OduncIslemi> OduncIslemleri { get; set; } = new List<OduncIslemi>();

    public bool MusaitMi => Durum == KopyaDurumu.Rafta;
}