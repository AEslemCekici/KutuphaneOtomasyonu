using System.ComponentModel.DataAnnotations;

namespace Kutuphane.Entities;

public enum CezaTuru
{
    [Display(Name = "Gecikme")] Gecikme = 1,
    [Display(Name = "Kayıp")] Kayip = 2,
    [Display(Name = "Hasar")] Hasar = 3
}