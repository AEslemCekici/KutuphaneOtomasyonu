namespace Kutuphane.Business;

/// <summary>
/// Kütüphane kuralı çiğnendiğinde fırlatılan hata.
/// Mesajı doğrudan kullanıcıya gösterilecek şekilde yazılır.
/// </summary>
public class IsKuraliException : Exception
{
    public IsKuraliException(string mesaj) : base(mesaj)
    {
    }

    public IsKuraliException(string mesaj, Exception icHata) : base(mesaj, icHata)
    {
    }
}