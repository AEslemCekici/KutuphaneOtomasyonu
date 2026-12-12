namespace Kutuphane.Entities;

/// <summary>Programı kullanan kütüphane çalışanı.</summary>
public class Personel : Kisi, IPasifeAlinabilir
{
    public string KullaniciAdi { get; set; } = string.Empty;

    /// <summary>Şifrenin kendisi değil, geri çevrilemez özeti (hash) saklanır.</summary>
    public string SifreHash { get; set; } = string.Empty;

    public PersonelRol Rol { get; set; } = PersonelRol.Gorevli;
    public bool AktifMi { get; set; } = true;

    public bool YoneticiMi => Rol == PersonelRol.Yonetici;
}