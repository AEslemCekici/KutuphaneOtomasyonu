namespace Kutuphane.Entities;

public class Ceza : BaseEntity
{
    private decimal _tutar;

    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    /// <summary>Cezaya yol açan ödünç işlemi.</summary>
    public int? OduncIslemiId { get; set; }
    public OduncIslemi? OduncIslemi { get; set; }

    public CezaTuru Tur { get; set; }

    public decimal Tutar
    {
        get => _tutar;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Ceza tutarı 0'dan büyük olmalıdır.");
            _tutar = value;
        }
    }

    public bool OdendiMi { get; set; }
    public DateTime? OdemeTarihi { get; set; }
    public string? Aciklama { get; set; }
}