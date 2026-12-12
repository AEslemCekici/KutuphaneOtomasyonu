namespace Kutuphane.Entities;

public class DisUye : Uye
{
    public string Adres { get; set; } = string.Empty;

    public override string UyeTipiAdi => "Dış Üye";
    public override int OduncLimiti => 2;
    public override int OduncSuresiGun => 15;
    public override int UzatmaHakki => 1;
}