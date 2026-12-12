namespace Kutuphane.Entities;

public class Kategori : BaseEntity, IPasifeAlinabilir
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Kategori adı boş bırakılamaz.");
            _ad = value.Trim();
        }
    }

    public string? Aciklama { get; set; }
    public bool AktifMi { get; set; } = true;

    public ICollection<Kitap> Kitaplar { get; set; } = new List<Kitap>();
}