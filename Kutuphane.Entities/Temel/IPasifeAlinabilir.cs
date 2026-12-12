namespace Kutuphane.Entities;

/// <summary>
/// Silinmek yerine pasife alınan varlıklar bu arayüzü uygular.
/// Böylece geçmiş kayıtlar (ödünçler, cezalar) bozulmaz.
/// </summary>
public interface IPasifeAlinabilir
{
    bool AktifMi { get; set; }
}