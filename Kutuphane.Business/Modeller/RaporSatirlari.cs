namespace Kutuphane.Business;

/// <summary>Ödünç geçmişi raporunda bir satır.</summary>
public record OduncGecmisiSatiri(
    string Barkod,
    string KitapAdi,
    string UyeNo,
    string UyeAdSoyad,
    DateTime VerilisTarihi,
    DateTime SonIadeTarihi,
    DateTime? IadeTarihi,
    string VerenPersonel,
    string Durum);

/// <summary>Kitap okunma istatistiği.</summary>
public record KitapIstatistigi(
    string KitapAdi,
    string Yazarlar,
    string Kategori,
    int OduncSayisi);

/// <summary>Üye okuma istatistiği.</summary>
public record UyeIstatistigi(
    string UyeNo,
    string AdSoyad,
    string UyeTipi,
    int OduncSayisi,
    int GecikmeliIadeSayisi);