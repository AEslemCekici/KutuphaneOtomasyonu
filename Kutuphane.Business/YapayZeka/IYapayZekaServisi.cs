namespace Kutuphane.Business;

/// <summary>
/// Yapay zeka servisi sözleşmesi. Gemini dışında bir servis kullanılmak istenirse
/// yalnızca bu arayüzü uygulayan yeni bir sınıf yazmak yeterlidir.
/// </summary>
public interface IYapayZekaServisi
{
    /// <summary>İstemi gönderir ve modelin JSON biçimindeki cevabını döndürür.</summary>
    Task<string> JsonCevapAlAsync(string istem, CancellationToken iptal = default);
}