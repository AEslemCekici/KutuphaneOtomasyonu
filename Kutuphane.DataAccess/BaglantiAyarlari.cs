using Microsoft.Extensions.Configuration;

namespace Kutuphane.DataAccess;

/// <summary>
/// appsettings.json dosyasını bulup veritabanı bağlantı cümlesini okur.
/// Dosya GitHub'a yüklenmediği için bağlantı bilgisi kodda yer almaz.
/// </summary>
public static class BaglantiAyarlari
{
    private const string DosyaAdi = "appsettings.json";
    private const string BaglantiAdi = "KutuphaneDb";

    public static string BaglantiCumlesiniOku()
    {
        string yol = AyarDosyasiniBul()
            ?? throw new FileNotFoundException(
                $"{DosyaAdi} bulunamadı. Kutuphane.UI projesinde appsettings.ornek.json dosyasını " +
                $"{DosyaAdi} adıyla kopyalayın.");

        IConfiguration ayarlar = new ConfigurationBuilder()
            .AddJsonFile(yol, optional: false)
            .Build();

        string? baglanti = ayarlar.GetConnectionString(BaglantiAdi);
        if (string.IsNullOrWhiteSpace(baglanti))
            throw new InvalidOperationException($"{DosyaAdi} içinde '{BaglantiAdi}' bağlantı cümlesi tanımlı değil.");

        return baglanti;
    }

    private static string? AyarDosyasiniBul()
    {
        // 1) Program çalışırken: dosya programın kendi klasöründedir.
        string calismaKlasoru = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
        if (File.Exists(calismaKlasoru))
            return calismaKlasoru;

        // 2) Geliştirme sırasında (tablo oluşturma komutları): üst klasörlerde
        //    Kutuphane.UI\appsettings.json aranır.
        foreach (string baslangic in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            DirectoryInfo? klasor = new DirectoryInfo(baslangic);
            while (klasor is not null)
            {
                string aday = Path.Combine(klasor.FullName, "Kutuphane.UI", DosyaAdi);
                if (File.Exists(aday))
                    return aday;
                klasor = klasor.Parent;
            }
        }

        return null;
    }
}