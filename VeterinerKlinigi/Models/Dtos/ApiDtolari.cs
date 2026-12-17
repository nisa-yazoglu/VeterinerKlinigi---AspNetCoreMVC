using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models.Dtos;

public class VeterinerDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string? Telefon { get; set; }
    public List<string> UzmanlikAlanlari { get; set; } = new();
    public List<string> Hizmetler { get; set; } = new();
}

public class UygunHekimDto
{
    public int VeterinerId { get; set; }
    public string VeterinerAdi { get; set; } = string.Empty;
    public List<string> Saatler { get; set; } = new();
}

public class EvcilHayvanDto
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string Irk { get; set; } = string.Empty;
    public DateOnly DogumTarihi { get; set; }
    public double Kilo { get; set; }
}

public class AsiKaydiDto
{
    public int Id { get; set; }
    public string AsiAdi { get; set; } = string.Empty;
    public DateOnly YapildigiTarih { get; set; }
    public DateOnly? SonrakiDozTarihi { get; set; }
}

public class AsiTakvimiDto
{
    public int EvcilHayvanId { get; set; }
    public string HayvanAdi { get; set; } = string.Empty;
    public List<AsiKaydiDto> Gecmis { get; set; } = new();
    public List<AsiKaydiDto> Yaklasan { get; set; } = new();
    public List<AsiKaydiDto> Geciken { get; set; } = new();
}

public class RandevuDto
{
    public int Id { get; set; }
    public string EvcilHayvan { get; set; } = string.Empty;
    public string Hizmet { get; set; } = string.Empty;
    public string Veteriner { get; set; } = string.Empty;
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string? MuayeneNotu { get; set; }
}

public class RandevuOlusturDto
{
    [Range(1, int.MaxValue, ErrorMessage = "evcilHayvanId zorunludur.")]
    public int EvcilHayvanId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "hizmetId zorunludur.")]
    public int HizmetId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "veterinerId zorunludur.")]
    public int VeterinerId { get; set; }

    [Required(ErrorMessage = "baslangic zorunludur.")]
    public DateTime? Baslangic { get; set; }
}

public class HizmetRaporDto
{
    public int HizmetId { get; set; }
    public string HizmetAdi { get; set; } = string.Empty;
    public int ToplamRandevu { get; set; }
    public int TamamlananRandevu { get; set; }
    public int IptalVeyaRed { get; set; }
    public decimal Ciro { get; set; }
}

public class HataDto
{
    public string Mesaj { get; set; } = string.Empty;
}
