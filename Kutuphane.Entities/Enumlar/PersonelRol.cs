using System.ComponentModel.DataAnnotations;

namespace Kutuphane.Entities;

public enum PersonelRol
{
    [Display(Name = "Yönetici")] Yonetici = 1,
    [Display(Name = "Görevli")] Gorevli = 2
}