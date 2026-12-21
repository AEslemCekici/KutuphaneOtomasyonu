namespace Kutuphane.Business;

/// <summary>Ceza listesinde gösterilen satır.</summary>
public record CezaSatiri(
    int Id,
    string UyeNo,
    string UyeAdSoyad,
    string Tur,
    string? KitapAdi,
    decimal Tutar,
    string? Aciklama,
    DateTime Tarih,
    bool OdendiMi,
    DateTime? OdemeTarihi);