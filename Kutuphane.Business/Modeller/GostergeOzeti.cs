namespace Kutuphane.Business;

/// <summary>Ana sayfadaki özet sayılar.</summary>
public record GostergeOzeti(
    int KitapSayisi,
    int KopyaSayisi,
    int OdunctekiKopya,
    int GecikenOdunc,
    int AktifUye,
    int BekleyenRezervasyon,
    decimal OdenmemisCeza);