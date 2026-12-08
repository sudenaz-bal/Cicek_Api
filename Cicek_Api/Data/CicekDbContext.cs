using Cicek_Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cicek_Api.Data;

public class CicekDbContext(DbContextOptions<CicekDbContext> options) : DbContext(options)
{
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Cicek> Cicekler => Set<Cicek>();
    public DbSet<Stok> Stoklar => Set<Stok>();
    public DbSet<Sepet> Sepetler => Set<Sepet>();
    public DbSet<SepetUrunu> SepetUrunleri => Set<SepetUrunu>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisDetay> SiparisDetaylari => Set<SiparisDetay>();
    public DbSet<Yorum> Yorumlar => Set<Yorum>();
    public DbSet<Favori> Favoriler => Set<Favori>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        base.OnModelCreating(mb);

        mb.Entity<Kullanici>().HasIndex(k => k.Email).IsUnique();

        mb.Entity<Cicek>().Property(c => c.Fiyat).HasPrecision(18, 2);
        mb.Entity<Siparis>().Property(s => s.ToplamTutar).HasPrecision(18, 2);
        mb.Entity<SiparisDetay>().Property(d => d.BirimFiyat).HasPrecision(18, 2);

        mb.Entity<Cicek>().HasOne(c => c.Kategori).WithMany(k => k.Cicekler)
            .HasForeignKey(c => c.KategoriId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Stok>().HasOne(s => s.Cicek).WithOne(c => c.Stok)
            .HasForeignKey<Stok>(s => s.CicekId).OnDelete(DeleteBehavior.Cascade);

        mb.Entity<Siparis>().HasOne(s => s.Kullanici).WithMany(k => k.Siparisler)
            .HasForeignKey(s => s.KullaniciId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<SiparisDetay>().HasOne(d => d.Cicek).WithMany()
            .HasForeignKey(d => d.CicekId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Favori>().HasIndex(f => new { f.KullaniciId, f.CicekId }).IsUnique();
        mb.Entity<Yorum>().HasIndex(y => new { y.KullaniciId, y.CicekId }).IsUnique();
    }
}
