using Microsoft.EntityFrameworkCore;
using OyunKafe.Entities;

namespace OyunKafe.DataAccess
{
    public class OyunKafeContext : DbContext
    {
        public DbSet<Masa> Masalar => Set<Masa>();
        public DbSet<Urun> Urunler => Set<Urun>();
        public DbSet<Musteri> Musteriler => Set<Musteri>();
        public DbSet<Oturum> Oturumlar => Set<Oturum>();
        public DbSet<OturumUrun> OturumUrunleri => Set<OturumUrun>();
        public DbSet<Rezervasyon> Rezervasyonlar => Set<Rezervasyon>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string dosyaYolu = Path.Combine(AppContext.BaseDirectory, "oyunkafe.db");
                optionsBuilder.UseSqlite($"Data Source={dosyaYolu}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Masa tablosu: PC ve PlayStation masalari ayni tabloda, "MasaTuru" sutunuyla ayrilir
            modelBuilder.Entity<Masa>(masa =>
            {
                masa.ToTable("Masalar");
                masa.Property(m => m.Ad).IsRequired().HasMaxLength(50);
                masa.HasDiscriminator<string>("MasaTuru")
                    .HasValue<PcMasa>("PC")
                    .HasValue<PlayStationMasa>("PlayStation");
            });

            modelBuilder.Entity<PcMasa>()
                .Property(m => m.EkranKarti).HasMaxLength(50);

            modelBuilder.Entity<PlayStationMasa>()
                .Property(m => m.KonsolModeli).HasMaxLength(20);

            modelBuilder.Entity<Urun>(urun =>
            {
                urun.ToTable("Urunler");
                urun.Property(u => u.Ad).IsRequired().HasMaxLength(50);
                urun.Property(u => u.Kategori).HasMaxLength(30);
            });

            modelBuilder.Entity<Musteri>(musteri =>
            {
                musteri.ToTable("Musteriler");
                musteri.Property(m => m.AdSoyad).IsRequired().HasMaxLength(100);
                musteri.Property(m => m.Telefon).HasMaxLength(20);
            });

            modelBuilder.Entity<Oturum>(oturum =>
            {
                oturum.ToTable("Oturumlar");

                // Veritabaninda 0/1 yerine "Nakit"/"Kart" olarak saklanir
                oturum.Property(o => o.Odeme).HasConversion<string>().HasMaxLength(10);

                // Bir masanin bircok oturumu olabilir; oturumu olan masa silinemez
                oturum.HasOne(o => o.Masa)
                      .WithMany()
                      .HasForeignKey(o => o.MasaId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Musteri istege bagli; musteri silinirse oturum kalir, baglanti bosalir
                oturum.HasOne(o => o.Musteri)
                      .WithMany()
                      .HasForeignKey(o => o.MusteriId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<OturumUrun>(siparis =>
            {
                siparis.ToTable("OturumUrunleri");

                // Oturum silinirse siparisleri de silinir
                siparis.HasOne(s => s.Oturum)
                       .WithMany(o => o.Siparisler)
                       .HasForeignKey(s => s.OturumId)
                       .OnDelete(DeleteBehavior.Cascade);

                // Siparisi olan urun silinemez
                siparis.HasOne(s => s.Urun)
                       .WithMany()
                       .HasForeignKey(s => s.UrunId)
                       .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Rezervasyon>(rezervasyon =>
            {
                rezervasyon.ToTable("Rezervasyonlar");

                // Masa veya musteri silinirse eski rezervasyonlari da silinir.
                // Bekleyen rezervasyonu olan kaydin silinmesini servisler engeller.
                rezervasyon.HasOne(r => r.Masa)
                           .WithMany()
                           .HasForeignKey(r => r.MasaId)
                           .OnDelete(DeleteBehavior.Cascade);

                rezervasyon.HasOne(r => r.Musteri)
                           .WithMany()
                           .HasForeignKey(r => r.MusteriId)
                           .OnDelete(DeleteBehavior.Cascade);
            });

            OrnekVerileriEkle(modelBuilder);
        }

        private static void OrnekVerileriEkle(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PcMasa>().HasData(
                new PcMasa { Id = 1, Ad = "PC-1", SaatlikUcret = 40, EkranKarti = "RTX 4060" },
                new PcMasa { Id = 2, Ad = "PC-2", SaatlikUcret = 40, EkranKarti = "RTX 4060" },
                new PcMasa { Id = 3, Ad = "PC-3", SaatlikUcret = 50, EkranKarti = "RTX 4070" },
                new PcMasa { Id = 4, Ad = "PC-4", SaatlikUcret = 50, EkranKarti = "RTX 4070" });

            modelBuilder.Entity<PlayStationMasa>().HasData(
                new PlayStationMasa { Id = 5, Ad = "PS-1", SaatlikUcret = 80, KonsolModeli = "PS5", KolSayisi = 2, EkKolUcreti = 20 },
                new PlayStationMasa { Id = 6, Ad = "PS-2", SaatlikUcret = 80, KonsolModeli = "PS5", KolSayisi = 2, EkKolUcreti = 20 },
                new PlayStationMasa { Id = 7, Ad = "PS-3", SaatlikUcret = 60, KonsolModeli = "PS4", KolSayisi = 2, EkKolUcreti = 15 });

            modelBuilder.Entity<Urun>().HasData(
                new Urun { Id = 1, Ad = "Çay", Kategori = "İçecek", Fiyat = 15, StokAdedi = 200 },
                new Urun { Id = 2, Ad = "Türk Kahvesi", Kategori = "İçecek", Fiyat = 40, StokAdedi = 100 },
                new Urun { Id = 3, Ad = "Kola", Kategori = "İçecek", Fiyat = 35, StokAdedi = 60 },
                new Urun { Id = 4, Ad = "Su", Kategori = "İçecek", Fiyat = 10, StokAdedi = 120 },
                new Urun { Id = 5, Ad = "Kaşarlı Tost", Kategori = "Yiyecek", Fiyat = 70, StokAdedi = 40 },
                new Urun { Id = 6, Ad = "Cips", Kategori = "Atıştırmalık", Fiyat = 30, StokAdedi = 50 });

            modelBuilder.Entity<Musteri>().HasData(
                new Musteri { Id = 1, AdSoyad = "Ahmet Yılmaz", Telefon = "0555 111 22 33", KayitTarihi = new DateTime(2026, 12, 1) },
                new Musteri { Id = 2, AdSoyad = "Mehmet Kaya", Telefon = "0555 444 55 66", KayitTarihi = new DateTime(2026, 12, 3) });
        }
    }
}
