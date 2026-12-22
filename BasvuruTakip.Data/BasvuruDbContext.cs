using Microsoft.EntityFrameworkCore;

namespace BasvuruTakip.Data;

public class BasvuruDbContext : DbContext
{
    public string DbPath { get; }

    public BasvuruDbContext()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StajIsBasvuruTakip");
        Directory.CreateDirectory(folder);
        DbPath = Path.Combine(folder, "basvurular.db");
    }

    public BasvuruDbContext(DbContextOptions<BasvuruDbContext> options)
        : base(options)
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StajIsBasvuruTakip");
        Directory.CreateDirectory(folder);
        DbPath = Path.Combine(folder, "basvurular.db");
    }

    public DbSet<Firma> Firmalar => Set<Firma>();
    public DbSet<BasvuruKaydi> BasvuruKayitlari => Set<BasvuruKaydi>();
    public DbSet<StajBasvurusu> Basvurular => Set<StajBasvurusu>();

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