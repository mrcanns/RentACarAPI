using Microsoft.EntityFrameworkCore;
using RentACarAPI.Models;

namespace RentACarAPI.Data
{
    public class AppDataContext : DbContext
    {
        public AppDataContext(DbContextOptions<AppDataContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Marka> Markalar { get; set; }
        public DbSet<Arac> Araclar { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Kiralama> Kiralamalar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Arac>()
                .HasIndex(a => a.Plaka)
                .IsUnique();

            modelBuilder.Entity<Arac>()
                .Property(a => a.GunlukUcret)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Arac>()
                .Property(a => a.DepozitoUcreti)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Arac>()
                .HasOne(a => a.Marka)
                .WithMany(m => m.Araclar)
                .HasForeignKey(a => a.MarkaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Musteri>()
                .HasIndex(m => m.TcKimlikNo)
                .IsUnique();

            modelBuilder.Entity<Musteri>()
                .HasIndex(m => m.EhliyetNo)
                .IsUnique();

            modelBuilder.Entity<Kiralama>()
                .Property(k => k.GunlukUcret)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Kiralama>()
                .Property(k => k.ToplamUcret)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Kiralama>()
                .Property(k => k.DepozitoTutari)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Kiralama>()
                .HasOne(k => k.Arac)
                .WithMany(a => a.Kiralamalar)
                .HasForeignKey(k => k.AracId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Kiralama>()
                .HasOne(k => k.Musteri)
                .WithMany(m => m.Kiralamalar)
                .HasForeignKey(k => k.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
