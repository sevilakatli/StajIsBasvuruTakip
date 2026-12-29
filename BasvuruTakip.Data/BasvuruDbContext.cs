using Microsoft.EntityFrameworkCore;

namespace BasvuruTakip.Data;

public class BasvuruDbContext : DbContext
{
    public string DbPath { get; }

    public BasvuruDbContext()
    {
        DbPath = OlusturDbYolu();
    }

    public BasvuruDbContext(DbContextOptions<BasvuruDbContext> options)
        : base(options)
    {
        DbPath = OlusturDbYolu();
    }

    private static string OlusturDbYolu()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StajIsBasvuruTakip");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, "basvurular_sunum.db");
    }

    public DbSet<Firma> Firmalar => Set<Firma>();
    public DbSet<BasvuruKaydi> BasvuruKayitlari => Set<BasvuruKaydi>();
    public DbSet<StajBasvurusu> StajBasvurulari => Set<StajBasvurusu>();
    public DbSet<BasvuruKaydi> Basvurular => Set<BasvuruKaydi>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Firma>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Ad).IsRequired().HasMaxLength(150);
        });

        modelBuilder.Entity<BasvuruKaydi>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasDiscriminator<string>("Discriminator")
                .HasValue<BasvuruKaydi>("BasvuruKaydi")
                .HasValue<StajBasvurusu>("StajBasvurusu")
                .HasValue<IsBasvurusu>("IsBasvurusu");

            entity.HasOne(e => e.Firma)
                .WithMany(f => f.Basvurular)
                .HasForeignKey(e => e.FirmaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StajBasvurusu>(entity =>
        {
            entity.Property(e => e.Pozisyon)
                .IsRequired()
                .HasMaxLength(150);
        });
    }
}