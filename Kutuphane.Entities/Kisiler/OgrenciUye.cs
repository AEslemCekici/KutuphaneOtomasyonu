namespace Kutuphane.Entities;

public class OgrenciUye : Uye
{
    public string OgrenciNo { get; set; } = string.Empty;
    public string Bolum { get; set; } = string.Empty;

    public override string UyeTipiAdi => "Öğrenci";
    public override int OduncLimiti => 3;
    public override int OduncSuresiGun => 15;
    public override int UzatmaHakki => 1;
}