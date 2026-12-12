using System.ComponentModel.DataAnnotations;

namespace Kutuphane.Entities;

public enum RezervasyonDurumu
{
    [Display(Name = "Sırada bekliyor")] Bekliyor = 1,
    [Display(Name = "Kitap ayrıldı")] Ayrildi = 2,
    [Display(Name = "Teslim edildi")] Tamamlandi = 3,
    [Display(Name = "İptal edildi")] IptalEdildi = 4,
    [Display(Name = "Süresi doldu")] SuresiDoldu = 5
}