using Microsoft.Extensions.Configuration;

namespace Kutuphane.Business;

/// <summary>Yapay zeka ayarları (appsettings.json → "Gemini" bölümü).</summary>
public record YapayZekaAyarlari(string ApiAnahtari, string Model)
{
    private const string VarsayilanModel = "gemini-3.5-flash";

    public static YapayZekaAyarlari Oku()
    {
        string yol = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(yol))
            throw new IsKuraliException("appsettings.json dosyası bulunamadı.");

        IConfiguration ayarlar = new ConfigurationBuilder().AddJsonFile(yol, optional: false).Build();

        string? anahtar = ayarlar["Gemini:ApiAnahtari"];
        if (string.IsNullOrWhiteSpace(anahtar) || anahtar.StartsWith("BURAYA"))
            throw new IsKuraliException(
                "Gemini API anahtarı tanımlı değil. appsettings.json dosyasındaki \"ApiAnahtari\" alanını doldurun.");

        string model = ayarlar["Gemini:Model"] is { Length: > 0 } m ? m : VarsayilanModel;
        return new YapayZekaAyarlari(anahtar.Trim(), model.Trim());
    }
}