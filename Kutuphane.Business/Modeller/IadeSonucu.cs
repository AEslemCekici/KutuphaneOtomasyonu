namespace Kutuphane.Business;

/// <summary>İade işleminin sonucu: gecikme, yazılan ceza ve varsa rezervasyon bilgisi.</summary>
public record IadeSonucu(
    string KitapAdi,
    string UyeAdSoyad,
    int GecikmeGunu,
    decimal CezaTutari,
    string? RezervasyonBilgisi);