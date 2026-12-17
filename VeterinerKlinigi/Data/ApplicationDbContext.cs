using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Hizmet> Hizmetler { get; set; } = null!;
    public DbSet<UzmanlikAlani> UzmanlikAlanlari { get; set; } = null!;
    public DbSet<Veteriner> Veterinerler { get; set; } = null!;
    public DbSet<Musaitlik> Musaitlikler { get; set; } = null!;
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; } = null!;
    public DbSet<AsiKaydi> AsiKayitlari { get; set; } = null!;
    public DbSet<Randevu> Randevular { get; set; } = null!;
    public DbSet<KlinikCalismaSaati> KlinikCalismaSaatleri { get; set; } = null!;
    public DbSet<McpAnahtari> McpAnahtarlari { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Hizmet>().Property(h => h.Ucret).HasConversion<double>();
        builder.Entity<Randevu>().Property(r => r.Ucret).HasConversion<double>();

        builder.Entity<Randevu>()
            .HasOne(r => r.Hizmet).WithMany()
            .HasForeignKey(r => r.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Randevu>()
            .HasOne(r => r.Veteriner).WithMany(v => v.Randevular)
            .HasForeignKey(r => r.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Veteriner>()
            .HasOne(v => v.Kullanici).WithMany()
            .HasForeignKey(v => v.KullaniciId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<KlinikCalismaSaati>()
            .HasIndex(k => k.Gun)
            .IsUnique();

        builder.Entity<McpAnahtari>()
            .HasIndex(a => a.AnahtarOzeti)
            .IsUnique();

        builder.Entity<McpAnahtari>()
            .HasOne(a => a.Kullanici).WithMany()
            .HasForeignKey(a => a.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
