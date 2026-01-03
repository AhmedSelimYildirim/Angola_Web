using System.ComponentModel.DataAnnotations;

namespace Angola_Web.Models;

public class Sehir
{
    public int Id { get; set; }

    [Display(Name = "Şehir Adı")]
    [Required(ErrorMessage = "Şehir adı boş bırakılamaz!")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nüfus bilgisi zorunludur!")]
    [Display(Name = "Nüfus")]
    public int Nufus { get; set; }

    // --- YENİ EKLENEN KISIM ---
    [Required]
    [Display(Name = "Sayım Yılı")]
    public int Yil { get; set; } = 2023; // Varsayılan 2023 olsun
}