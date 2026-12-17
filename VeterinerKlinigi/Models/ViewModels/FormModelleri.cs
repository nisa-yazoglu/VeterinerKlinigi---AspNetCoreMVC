using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace VeterinerKlinigi.Models.ViewModels;

public class VeterinerFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(50)]
    public string Soyad { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [StringLength(20)]
    public string? Telefon { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    [Display(Name = "Giriş E-postası")]
    public string? Email { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [Display(Name = "Şifre")]
    public string? Sifre { get; set; }

    public bool HesabiVar { get; set; }

    public List<int> SeciliUzmanlikIdleri { get; set; } = new();
    public List<int> SeciliHizmetIdleri { get; set; } = new();

    [ValidateNever]
    public List<SelectListItem> Uzmanliklar { get; set; } = new();

    [ValidateNever]
    public List<SelectListItem> HizmetSecenekleri { get; set; } = new();
}

public class RandevuOlusturViewModel
{
    [Required(ErrorMessage = "Evcil hayvan seçiniz.")]
    [Display(Name = "Evcil Hayvan")]
    public int? EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Hizmet seçiniz.")]
    [Display(Name = "Hizmet")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "Veteriner seçiniz.")]
    [Display(Name = "Veteriner")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "Tarih seçiniz.")]
    [DataType(DataType.Date)]
    [Display(Name = "Tarih")]
    public DateTime? Tarih { get; set; }

    [Required(ErrorMessage = "Saat seçiniz.")]
    [DataType(DataType.Time)]
    [DisplayFormat(DataFormatString = "{0:HH:mm}", ApplyFormatInEditMode = true)]
    [Display(Name = "Saat")]
    public TimeOnly? Saat { get; set; }

    [ValidateNever]
    public List<SelectListItem> EvcilHayvanlar { get; set; } = new();

    [ValidateNever]
    public List<SelectListItem> HizmetListesi { get; set; } = new();

    [ValidateNever]
    public List<SelectListItem> VeterinerListesi { get; set; } = new();
}

public class RandevuDuzenleViewModel
{
    public int Id { get; set; }

    [ValidateNever]
    public string HayvanAdi { get; set; } = string.Empty;

    [ValidateNever]
    public string HizmetAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veteriner seçiniz.")]
    [Display(Name = "Veteriner")]
    public int? VeterinerId { get; set; }

    [Required(ErrorMessage = "Tarih/saat giriniz.")]
    [Display(Name = "Tarih / Saat")]
    public DateTime? BaslangicZamani { get; set; }

    [Display(Name = "Durum")]
    public RandevuDurumu Durum { get; set; }

    [StringLength(2000)]
    [Display(Name = "Muayene Notu")]
    public string? MuayeneNotu { get; set; }

    [ValidateNever]
    public List<SelectListItem> VeterinerListesi { get; set; } = new();
}

public class MuayeneNotuViewModel
{
    public int RandevuId { get; set; }

    [ValidateNever]
    public Randevu? Randevu { get; set; }

    [Required(ErrorMessage = "Muayene notu boş olamaz.")]
    [StringLength(2000)]
    [Display(Name = "Muayene Notu")]
    public string MuayeneNotu { get; set; } = string.Empty;
}
