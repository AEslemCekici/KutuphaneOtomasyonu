namespace Kutuphane.Entities;

/// <summary>
/// Tüm kopyaları ödünçte olan bir kitap için sıraya girme.
/// Sıra, kayıt tarihine göre belirlenir.
/// </summary>
public class Rezervasyon : BaseEntity
{
    public int KitapId { get; set; }
    public Kitap Kitap { get; set; } = null!;

    public int UyeId { get; set; }
    public Uye Uye { get; set; } = null!;

    public RezervasyonDurumu Durum { get; set; } = RezervasyonDurumu.Bekliyor;

    /// <summary>Kitap iade edilince üye için ayrılan kopya.</summary>
    public int? AyrilanKopyaId { get; set; }
    public KitapKopyasi? AyrilanKopya { get; set; }

    /// <summary>Üyenin ayrılan kitabı alması gereken son tarih.</summary>
    public DateTime? AyrilmaBitisTarihi { get; set; }
}