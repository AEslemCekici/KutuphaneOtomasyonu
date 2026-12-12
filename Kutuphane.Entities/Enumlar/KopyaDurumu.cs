using System.ComponentModel.DataAnnotations;

namespace Kutuphane.Entities;

public enum KopyaDurumu
{
    [Display(Name = "Rafta")] Rafta = 1,
    [Display(Name = "Ödünçte")] Oduncte = 2,
    [Display(Name = "Ayrıldı")] Ayrildi = 3,
    [Display(Name = "Kayıp")] Kayip = 4,
    [Display(Name = "Hasarlı")] Hasarli = 5
}