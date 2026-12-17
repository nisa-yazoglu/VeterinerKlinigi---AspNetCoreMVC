using VeterinerKlinigi.Models.Dtos;

namespace VeterinerKlinigi.Models.ViewModels;

public class AnaSayfaViewModel
{
    public List<Hizmet> Hizmetler { get; set; } = new();
    public List<Veteriner> Veterinerler { get; set; } = new();
    public List<KlinikCalismaSaati> CalismaSaatleri { get; set; } = new();
}

public class AdminPanelViewModel
{
    public List<Randevu> BekleyenRandevular { get; set; } = new();
}

public class EvcilHayvanDetayViewModel
{
    public EvcilHayvan Hayvan { get; set; } = null!;
    public AsiTakvimiDto AsiTakvimi { get; set; } = new();
    public List<Randevu> Randevular { get; set; } = new();
    public bool YonetebilirMi { get; set; }
    public bool RandevuAlabilirMi { get; set; }
}

public class McpErisimViewModel
{
    public string? MevcutOnek { get; set; }
    public DateTime? OlusturulmaZamani { get; set; }
    public string? YeniAnahtar { get; set; }
    public string SunucuAdresi { get; set; } = string.Empty;
}
