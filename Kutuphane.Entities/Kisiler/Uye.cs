namespace Kutuphane.Entities;

/// <summary>
/// Tüm üye tiplerinin ortak atası. Her üye tipi kendi ödünç kurallarını
/// kendisi belirler (çok biçimlilik).
/// </summary>
public abstract class Uye : Kisi, IPasifeAlinabilir
{
    /// <summary>Kütüphane kartı numarası (ör. U-00001).</summary>
    public string UyeNo { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;

    // Her alt sınıf bu kuralları kendisi belirlemek zorundadır:
    public abstract string UyeTipiAdi { get; }
    public abstract int OduncLimiti { get; }
    public abstract int OduncSuresiGun { get; }
    public abstract int UzatmaHakki { get; }

    // İlişkiler
    public ICollection<OduncIslemi> OduncIslemleri { get; set; } = new List<OduncIslemi>();
    public ICollection<Rezervasyon> Rezervasyonlar { get; set; } = new List<Rezervasyon>();
    public ICollection<Ceza> Cezalar { get; set; } = new List<Ceza>();
}