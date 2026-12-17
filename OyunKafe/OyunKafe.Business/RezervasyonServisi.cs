using Microsoft.EntityFrameworkCore;
using OyunKafe.DataAccess;
using OyunKafe.Entities;

namespace OyunKafe.Business
{
    public class RezervasyonServisi
    {
        public List<Rezervasyon> TumunuGetir()
        {
            using var context = new OyunKafeContext();
            return context.Rezervasyonlar
                .Include(r => r.Masa)
                .Include(r => r.Musteri)
                .OrderByDescending(r => r.Baslangic)
                .ToList();
        }

        // Bugun icin bekleyen rezervasyonlar, en yakin olan once (ana ekrandaki kartlar icin)
        public List<Rezervasyon> BugunBekleyenler()
        {
            DateTime simdi = DateTime.Now;
            DateTime yarin = DateTime.Today.AddDays(1);

            using var context = new OyunKafeContext();
            return context.Rezervasyonlar
                .Include(r => r.Musteri)
                .Where(r => !r.Geldi && r.Bitis > simdi && r.Baslangic < yarin)
                .OrderBy(r => r.Baslangic)
                .ToList();
        }

        public void Ekle(Rezervasyon rezervasyon)
        {
            using var context = new OyunKafeContext();
            Dogrula(context, rezervasyon);
            new Repository<Rezervasyon>(context).Ekle(rezervasyon);
        }

        public void Guncelle(Rezervasyon rezervasyon)
        {
            using var context = new OyunKafeContext();
            if (context.Rezervasyonlar.Any(r => r.Id == rezervasyon.Id && r.Geldi))
                throw new IsKuraliException("Müşterisi gelmiş bir rezervasyon değiştirilemez.");

            Dogrula(context, rezervasyon);
            new Repository<Rezervasyon>(context).Guncelle(rezervasyon);
        }

        public void Sil(int rezervasyonId)
        {
            using var context = new OyunKafeContext();
            var rezervasyon = context.Rezervasyonlar.Find(rezervasyonId)
                ?? throw new IsKuraliException("Rezervasyon bulunamadı.");

            new Repository<Rezervasyon>(context).Sil(rezervasyon);
        }

        private static void Dogrula(OyunKafeContext context, Rezervasyon yeni)
        {
            if (!context.Masalar.Any(m => m.Id == yeni.MasaId))
                throw new IsKuraliException("Lütfen bir masa seçin.");

            if (!context.Musteriler.Any(m => m.Id == yeni.MusteriId))
                throw new IsKuraliException("Lütfen bir müşteri seçin.");

            if (yeni.Baslangic < DateTime.Now)
                throw new IsKuraliException("Geçmiş bir zamana rezervasyon yapılamaz.");

            // Iki aralik, biri digeri bitmeden basliyorsa cakisir
            var cakisan = context.Rezervasyonlar.FirstOrDefault(r =>
                r.Id != yeni.Id && r.MasaId == yeni.MasaId && !r.Geldi &&
                r.Baslangic < yeni.Bitis && yeni.Baslangic < r.Bitis);

            if (cakisan != null)
                throw new IsKuraliException(
                    $"Bu masa {cakisan.Baslangic:dd.MM.yyyy HH:mm} - {cakisan.Bitis:HH:mm} arasında zaten rezerve.");
        }
    }
}
