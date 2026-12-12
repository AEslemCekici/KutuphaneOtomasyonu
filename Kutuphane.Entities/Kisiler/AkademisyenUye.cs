namespace Kutuphane.Entities;

public class AkademisyenUye : Uye
{
    /// <summary>Ör. Prof. Dr., Doç. Dr., Dr. Öğr. Üyesi, Öğr. Gör., Arş. Gör.</summary>
    public string Unvan { get; set; } = string.Empty;
    public string Bolum { get; set; } = string.Empty;

    public override string UyeTipiAdi => "Akademisyen";
    public override int OduncLimiti => 5;
    public override int OduncSuresiGun => 30;
    public override int UzatmaHakki => 2;
}