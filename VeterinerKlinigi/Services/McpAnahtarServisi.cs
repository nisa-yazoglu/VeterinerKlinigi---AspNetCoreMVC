using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public class McpAnahtarServisi
{
    private readonly ApplicationDbContext _db;

    public McpAnahtarServisi(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<string> YeniAnahtarOlusturAsync(string kullaniciId)
    {
        await _db.McpAnahtarlari.Where(a => a.KullaniciId == kullaniciId).ExecuteDeleteAsync();

        var anahtar = "vk_" + Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant();

        _db.McpAnahtarlari.Add(new McpAnahtari
        {
            KullaniciId = kullaniciId,
            AnahtarOzeti = Ozet(anahtar),
            Onek = anahtar[..8],
            OlusturulmaZamani = DateTime.Now
        });
        await _db.SaveChangesAsync();

        return anahtar;
    }

    public Task<McpAnahtari?> MevcutAnahtarAsync(string kullaniciId) =>
        _db.McpAnahtarlari.FirstOrDefaultAsync(a => a.KullaniciId == kullaniciId);

    public Task<int> SilAsync(string kullaniciId) =>
        _db.McpAnahtarlari.Where(a => a.KullaniciId == kullaniciId).ExecuteDeleteAsync();

    public async Task<string?> KullaniciIdBulAsync(string anahtar)
    {
        if (string.IsNullOrWhiteSpace(anahtar)) return null;

        var ozet = Ozet(anahtar);
        return await _db.McpAnahtarlari
            .Where(a => a.AnahtarOzeti == ozet)
            .Select(a => a.KullaniciId)
            .FirstOrDefaultAsync();
    }

    private static string Ozet(string metin) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(metin)));
}
