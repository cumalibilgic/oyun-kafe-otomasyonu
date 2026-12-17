using OyunKafe.DataAccess;
using OyunKafe.Entities;

namespace OyunKafe.Business
{
    public class MusteriServisi
    {
        public List<Musteri> TumunuGetir()
        {
            using var context = new OyunKafeContext();
            return context.Musteriler.OrderBy(m => m.AdSoyad).ToList();
        }

        public void Ekle(Musteri musteri)
        {
            Dogrula(musteri);

            using var context = new OyunKafeContext();
            new Repository<Musteri>(context).Ekle(musteri);
        }

        public void Guncelle(Musteri musteri)
        {
            Dogrula(musteri);

            using var context = new OyunKafeContext();
            new Repository<Musteri>(context).Guncelle(musteri);
        }

        public void Sil(int musteriId)
        {
            using var context = new OyunKafeContext();
            var musteri = context.Musteriler.Find(musteriId)
                ?? throw new IsKuraliException("Müşteri bulunamadı.");

            if (context.Rezervasyonlar.Any(r => r.MusteriId == musteriId && !r.Geldi && r.Bitis > DateTime.Now))
                throw new IsKuraliException("Bekleyen rezervasyonu olan müşteri silinemez.");

            new Repository<Musteri>(context).Sil(musteri);
        }

        private static void Dogrula(Musteri musteri)
        {
            if (string.IsNullOrWhiteSpace(musteri.AdSoyad))
                throw new IsKuraliException("Müşteri adı soyadı boş olamaz.");

            if (!string.IsNullOrWhiteSpace(musteri.Telefon) && musteri.Telefon.Count(char.IsDigit) < 10)
                throw new IsKuraliException("Telefon numarası en az 10 rakam içermelidir.");
        }
    }
}
