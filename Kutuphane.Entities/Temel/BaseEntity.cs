namespace Kutuphane.Entities;

/// <summary>
/// Tüm varlık sınıflarının ortak atası. Doğrudan nesnesi oluşturulamaz.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime KayitTarihi { get; set; } = DateTime.Now;
    public DateTime? GuncellemeTarihi { get; set; }
}