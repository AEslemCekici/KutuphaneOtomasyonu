namespace Kutuphane.Business;

/// <summary>Asistanın önerdiği veya bulduğu bir kitap (Not: öneri gerekçesi).</summary>
public record AsistanKitapSatiri(
    int KitapId,
    string KitapAdi,
    string Yazarlar,
    string Kategori,
    int SayfaSayisi,
    int BasimYili,
    int RaftakiKopya,
    string Not);

/// <summary>Doğal dille arama sonucu: bulunan kitaplar ve asistanın isteği nasıl yorumladığı.</summary>
public record KitapAramaSonucu(List<AsistanKitapSatiri> Kitaplar, string Aciklama);