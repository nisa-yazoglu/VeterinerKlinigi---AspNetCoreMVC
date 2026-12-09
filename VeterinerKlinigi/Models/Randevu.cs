using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public enum RandevuDurumu
{
    Bekliyor,
    Onaylandi,
    Reddedildi,
    Tamamlandi,
    IptalEdildi
}

public class Randevu
{
    public int Id { get; set; }

    [Display(Name = "Evcil Hayvan")]
    public int EvcilHayvanId { get; set; }
    public EvcilHayvan? EvcilHayvan { get; set; }

    [Display(Name = "Hizmet")]
    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }

    [Display(Name = "Veteriner")]
    public int VeterinerId { get; set; }
    public Veteriner? Veteriner { get; set; }

    [Display(Name = "Tarih / Saat")]
    public DateTime BaslangicZamani { get; set; }

    // Randevu alındığı andaki süre ve ücretin kopyası
    [Display(Name = "Süre (dk)")]
    public int SureDakika { get; set; }

    [Display(Name = "Ücret (₺)")]
    public decimal Ucret { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

    [StringLength(2000)]
    [Display(Name = "Muayene Notu")]
    public string? MuayeneNotu { get; set; }

    public DateTime OlusturulmaZamani { get; set; } = DateTime.Now;

    // Veritabanına yazılmaz; çakışma kontrolünde kullanacağız
    public DateTime BitisZamani => BaslangicZamani.AddMinutes(SureDakika);
}