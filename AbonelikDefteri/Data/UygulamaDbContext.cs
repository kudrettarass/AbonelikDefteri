using AbonelikDefteri.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace AbonelikDefteri.Data;

public class UygulamaDbContext : IdentityDbContext<Kullanici>
{
    public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options) { }

    public DbSet<Abonelik> Abonelikler => Set<Abonelik>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Kullanici>().Property(k => k.HatirlatmaGunu) .HasDefaultValue(3);
        builder.Entity<Kullanici>(e =>
        {
            e.Property(k => k.TakvimAnahtariOzeti).HasMaxLength(64);
            e.HasIndex(k => k.TakvimAnahtariOzeti).IsUnique();
        });

        builder.Entity<Abonelik>(e =>
        {
            e.HasIndex(a => new { a.KullaniciId, a.SonrakiYenileme });
            e.Property(a => a.Kategori).HasConversion<string>().HasMaxLength(30);
            e.Property(a => a.Donem).HasConversion<string>().HasMaxLength(30);
            e.Property(a => a.Durum).HasConversion<string>().HasMaxLength(30);
            e.Property(a => a.ParaBirimi).HasMaxLength(3);

            e.HasOne(a => a.Kullanici)
                .WithMany()
                .HasForeignKey(a => a.KullaniciId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}