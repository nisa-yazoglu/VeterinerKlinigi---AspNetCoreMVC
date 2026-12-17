using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class KlinikCalismaSaati : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "Gün")]
    public DayOfWeek Gun { get; set; }

    [DataType(DataType.Time)]
    [DisplayFormat(DataFormatString = "{0:HH:mm}", ApplyFormatInEditMode = true)]
    [Display(Name = "Açılış")]
    public TimeOnly AcilisSaati { get; set; }

    [DataType(DataType.Time)]
    [DisplayFormat(DataFormatString = "{0:HH:mm}", ApplyFormatInEditMode = true)]
    [Display(Name = "Kapanış")]
    public TimeOnly KapanisSaati { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (KapanisSaati <= AcilisSaati)
        {
            yield return new ValidationResult(
                "Kapanış saati açılış saatinden sonra olmalıdır.",
                new[] { nameof(KapanisSaati) });
        }
    }
}
