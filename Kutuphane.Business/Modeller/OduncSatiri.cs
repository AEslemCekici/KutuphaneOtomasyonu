namespace Kutuphane.Business;

/// <summary>Ödünç listelerinde gösterilen tek satırlık özet bilgi.</summary>
public record OduncSatiri(
    int OduncId,
    string Barkod,
    string KitapAdi,
    string UyeNo,
    string UyeAdSoyad,
    DateTime VerilisTarihi,
    DateTime SonIadeTarihi,
    int UzatmaSayisi,
    int GecikmeGunu)
{
    public bool GeciktiMi => GecikmeGunu > 0;
}