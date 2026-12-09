using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Models;

public class Veteriner
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50)]
    public string Soyad { get; set; } = string.Empty;

    [Phone]
    [StringLength(20)]
    public string? Telefon { get; set; }

    // Hekimin sisteme giriş yaptığı hesap (Veteriner rolü)
    public string? KullaniciId { get; set; }
    public IdentityUser? Kullanici { get; set; }

    public ICollection<UzmanlikAlani> UzmanlikAlanlari { get; set; } = new List<UzmanlikAlani>();
    public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
    public ICollection<Musaitlik> Musaitlikler { get; set; } = new List<Musaitlik>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();

    // Veritabanına yazılmaz, sadece ekranda göstermek için
    public string AdSoyad => $"{Ad} {Soyad}";
}