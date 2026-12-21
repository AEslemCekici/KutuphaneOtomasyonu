using Kutuphane.Entities;

namespace Kutuphane.Business;

/// <summary>Rezervasyon listesinde gösterilen satır.</summary>
public record RezervasyonSatiri(
    int Id,
    string KitapAdi,
    string UyeNo,
    string UyeAdSoyad,
    string Telefon,
    RezervasyonDurumu Durum,
    string DurumAdi,
    DateTime KayitTarihi,
    int? SiraNo,
    string? AyrilanBarkod,
    DateTime? AyrilmaBitisTarihi)
{
    public bool AktifMi => Durum is RezervasyonDurumu.Bekliyor or RezervasyonDurumu.Ayrildi;
}