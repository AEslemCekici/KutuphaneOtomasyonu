using System.Security.Cryptography;

namespace Kutuphane.Business;

/// <summary>
/// Şifreleri geri çevrilemez biçimde (PBKDF2 + tuz) saklar ve doğrular.
/// Kayıt biçimi: "tekrarSayisi.tuz.hash"
/// </summary>
public static class SifreGuvenligi
{
    private const int TuzBoyutu = 16;
    private const int HashBoyutu = 32;
    private const int TekrarSayisi = 100_000;

    public static string Hashle(string sifre)
    {
        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < 6)
            throw new IsKuraliException("Şifre en az 6 karakter olmalıdır.");

        byte[] tuz = RandomNumberGenerator.GetBytes(TuzBoyutu);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, TekrarSayisi, HashAlgorithmName.SHA256, HashBoyutu);

        return $"{TekrarSayisi}.{Convert.ToBase64String(tuz)}.{Convert.ToBase64String(hash)}";
    }

    public static bool Dogrula(string sifre, string kayitliHash)
    {
        string[] parcalar = kayitliHash.Split('.');
        if (parcalar.Length != 3 || !int.TryParse(parcalar[0], out int tekrar))
            return false;

        byte[] tuz = Convert.FromBase64String(parcalar[1]);
        byte[] beklenen = Convert.FromBase64String(parcalar[2]);
        byte[] hesaplanan = Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, tekrar, HashAlgorithmName.SHA256, beklenen.Length);

        // Sabit sürede karşılaştırma: saldırganın süre ölçerek tahmin yapmasını engeller.
        return CryptographicOperations.FixedTimeEquals(hesaplanan, beklenen);
    }
}