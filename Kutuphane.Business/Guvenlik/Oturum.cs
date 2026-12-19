using Kutuphane.Entities;

namespace Kutuphane.Business;

/// <summary>Programa giriş yapmış personelin bilgisi.</summary>
public static class Oturum
{
    public static Personel? AktifPersonel { get; private set; }

    public static bool AcikMi => AktifPersonel is not null;
    public static bool YoneticiMi => AktifPersonel?.YoneticiMi == true;

    internal static void Ac(Personel personel) => AktifPersonel = personel;

    public static void Kapat() => AktifPersonel = null;
}