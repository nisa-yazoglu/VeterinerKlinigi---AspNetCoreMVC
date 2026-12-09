using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

// Hekimin haftalık çalışma aralığı. Örnek: Pazartesi 09:00-17:00
public class Musaitlik
{
    public int Id { get; set; }

    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    [Display(Name = "Gün")]
    public DayOfWeek Gun { get; set; }

    [DataType(DataType.Time)]
    [Display(Name = "Başlangıç")]
    public TimeOnly BaslangicSaati { get; set; }

    [DataType(DataType.Time)]
    [Display(Name = "Bitiş")]
    public TimeOnly BitisSaati { get; set; }
}