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

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Identity tablolarının (AspNetUsers vb.) kurulması için şart
        base.OnModelCreating(builder);

        // SQLite decimal'i toplayıp sıralayamıyor; double olarak saklıyoruz
        builder.Entity<Hizmet>().Property(h => h.Ucret).HasConversion<double>();
        builder.Entity<Randevu>().Property(r => r.Ucret).HasConversion<double>();

        // Hizmet veya veteriner silinince geçmiş randevular silinmesin
        builder.Entity<Randevu>()
            .HasOne(r => r.Hizmet).WithMany()
            .HasForeignKey(r => r.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Randevu>()
            .HasOne(r => r.Veteriner).WithMany(v => v.Randevular)
            .HasForeignKey(r => r.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Veterinerin giriş hesabı silinirse veteriner kaydı dursun
        builder.Entity<Veteriner>()
            .HasOne(v => v.Kullanici).WithMany()
            .HasForeignKey(v => v.KullaniciId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}