using Kutuphane.Entities;

namespace Kutuphane.Business;

/// <summary>Bir üyenin ödünç durumu: aktif ödünçleri, cezası ve kitap alıp alamayacağı.</summary>
public record UyeOduncDurumu(
    Uye Uye,
    List<OduncSatiri> AktifOduncler,
    decimal OdenmemisCeza,
    string? EngelNedeni)
{
    public int KalanHak => Math.Max(0, Uye.OduncLimiti - AktifOduncler.Count);
    public bool KitapAlabilirMi => EngelNedeni is null;
}