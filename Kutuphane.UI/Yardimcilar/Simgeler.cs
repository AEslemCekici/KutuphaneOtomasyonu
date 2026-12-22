using System.IO;
using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace Kutuphane.UI;

/// <summary>
/// DevExpress'in hazır simge kütüphanesinde anahtar kelimeyle simge arar.
/// Bulunamazsa null döner; düğme simgesiz kalır, program etkilenmez.
/// </summary>
public static class Simgeler
{
    // Kütüphanedeki tüm SVG simge adları (ilk kullanımda bir kez okunur)
    private static readonly Lazy<string[]> SvgAdlari = new(() =>
        ImageResourceCache.Default.GetAllResourceKeys()
            .Where(ad => ad.StartsWith("svgimages/", StringComparison.OrdinalIgnoreCase) &&
                         ad.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            .OrderBy(ad => ad.Length)
            .ToArray());

    /// <summary>Anahtar kelimeleri sırayla dener; ilk eşleşen simgeyi döndürür.</summary>
    public static SvgImage? Bul(params string[] anahtarKelimeler)
    {
        try
        {
            foreach (string kelime in anahtarKelimeler)
            {
                string? ad = SvgAdlari.Value.FirstOrDefault(a =>
                    Path.GetFileNameWithoutExtension(a).Contains(kelime, StringComparison.OrdinalIgnoreCase));

                if (ad is not null)
                    return ImageResourceCache.Default.GetSvgImage(ad);
            }
        }
        catch (Exception)
        {
            // Simge kütüphanesi okunamazsa düğmeler simgesiz gösterilir.
        }

        return null;
    }
}