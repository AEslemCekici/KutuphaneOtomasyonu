namespace Kutuphane.Entities;

/// <summary>Yöneticinin değiştirebildiği sistem ayarları (tek satır).</summary>
public class Ayar : BaseEntity
{
    /// <summary>Geciken her gün için ceza (TL).</summary>
    public decimal GunlukGecikmeCezasi { get; set; } = 5m;

    /// <summary>İade edilen kitabın rezervasyon sahibine ayrıldığı gün sayısı.</summary>
    public int RezervasyonBeklemeGun { get; set; } = 3;

    /// <summary>Kitabı bekleyen biri varken yapılan uzatmanın gün sayısı.</summary>
    public int BekleyenVarkenUzatmaGun { get; set; } = 7;
}