using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Models;

public class McpAnahtari
{
    public int Id { get; set; }

    public string KullaniciId { get; set; } = string.Empty;
    public IdentityUser? Kullanici { get; set; }

    public string AnahtarOzeti { get; set; } = string.Empty;

    public string Onek { get; set; } = string.Empty;

    public DateTime OlusturulmaZamani { get; set; } = DateTime.Now;
}
