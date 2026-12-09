using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class UzmanlikAlani
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Uzmanlık adı zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Uzmanlık Alanı")]
    public string Ad { get; set; } = string.Empty;   // Küçük hayvan, Cerrahi, Dermatoloji...

    public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
}