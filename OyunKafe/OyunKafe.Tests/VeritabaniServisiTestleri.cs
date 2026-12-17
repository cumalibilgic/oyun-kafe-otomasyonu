using Microsoft.EntityFrameworkCore;
using OyunKafe.Business;
using OyunKafe.DataAccess;

namespace OyunKafe.Tests
{
    public class VeritabaniServisiTestleri : VeritabaniTesti
    {
        [Fact]
        public void MigrationGecmisiOlmayanEskiVeritabani_KayitlariylaGuncellenir()
        {
            // Eski surumun veritabanini taklit et: yalnizca ilk sema var, migration gecmisi yok
            using (var context = new OyunKafeContext())
            {
                context.Database.EnsureDeleted();
                context.Database.Migrate(context.Database.GetMigrations().First());
                context.Database.ExecuteSqlRaw("DROP TABLE __EFMigrationsHistory");
                context.Database.ExecuteSqlRaw("UPDATE Urunler SET StokAdedi = 7 WHERE Id = 3");
            }

            VeritabaniServisi.Hazirla();

            using var yeni = new OyunKafeContext();
            Assert.Empty(yeni.Database.GetPendingMigrations());
            Assert.Equal(7, yeni.Urunler.Find(3)!.StokAdedi);
            Assert.Empty(yeni.Oturumlar.ToList()); // guncel modelin tum sutunlari okunabiliyor
        }

        [Fact]
        public void Hazirla_TekrarCagrilabilir()
        {
            VeritabaniServisi.Hazirla();
            using var context = new OyunKafeContext();
            Assert.Equal(7, context.Masalar.Count());
        }
    }
}
