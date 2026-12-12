namespace Kutuphane.Entities;

public class Yazar : BaseEntity, IPasifeAlinabilir
{
    private string _ad = string.Empty;

    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Yazar adı boş bırakılamaz.");
            _ad = value.Trim();
        }
    }

    /// <summary>İsteğe bağlı; tek isimle bilinen yazarlar için boş kalabilir.</summary>
    public string? Soyad { get; set; }
    public string? Ulke { get; set; }
    public bool AktifMi { get; set; } = true;

    /// <summary>Bir yazarın birden çok kitabı olabilir (çoka-çok ilişki).</summary>
    public ICollection<Kitap> Kitaplar { get; set; } = new List<Kitap>();

    public string AdSoyad => $"{Ad} {Soyad}".Trim();
}