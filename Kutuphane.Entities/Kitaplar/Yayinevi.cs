namespace Kutuphane.Entities;

public class Yayinevi : BaseEntity, IPasifeAlinabilir
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Yayınevi adı boş bırakılamaz.");
            _ad = value.Trim();
        }
    }

    public string? Sehir { get; set; }
    public bool AktifMi { get; set; } = true;

    public ICollection<Kitap> Kitaplar { get; set; } = new List<Kitap>();
}