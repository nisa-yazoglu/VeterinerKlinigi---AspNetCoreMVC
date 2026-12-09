using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VeterinerKlinigi.Models;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tür zorunludur.")]
    [StringLength(30)]
    [Display(Name = "Tür")]
    public string Tur { get; set; } = string.Empty;   // Kedi, Köpek, Kuş...

    [Required(ErrorMessage = "Irk zorunludur.")]
    [StringLength(50)]
    public string Irk { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateTime DogumTarihi { get; set; }

    [Range(0.01, 500, ErrorMessage = "Kilo 0,01 ile 500 arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public double Kilo { get; set; }

    [Display(Name = "Fotoğraf")]
    public string? FotografYolu { get; set; }

    // Sahibi formdan gelmeyecek, giriş yapan kullanıcıdan biz dolduracağız
    [ValidateNever]
    public string SahipId { get; set; } = string.Empty;
    public IdentityUser? Sahip { get; set; }

    public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}