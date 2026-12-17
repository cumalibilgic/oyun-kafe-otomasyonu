using OyunKafe.DataAccess;
using OyunKafe.Entities;

namespace OyunKafe.Business
{
    public class MasaServisi
    {
        public List<Masa> TumunuGetir()
        {
            using var context = new OyunKafeContext();
            return context.Masalar.OrderBy(m => m.Id).ToList();
        }

        public void Ekle(Masa masa)
        {
            Dogrula(masa);

            using var context = new OyunKafeContext();
            if (context.Masalar.Any(m => m.Ad == masa.Ad))
                throw new IsKuraliException($"'{masa.Ad}' adında bir masa zaten var.");

            new Repository<Masa>(context).Ekle(masa);
        }

        public void Guncelle(Masa masa)
        {
            Dogrula(masa);

            using var context = new OyunKafeContext();
            if (context.Masalar.Any(m => m.Ad == masa.Ad && m.Id != masa.Id))
                throw new IsKuraliException($"'{masa.Ad}' adında başka bir masa var.");

            new Repository<Masa>(context).Guncelle(masa);
        }

        public void Sil(int masaId)
        {
            using var context = new OyunKafeContext();
            var masa = context.Masalar.Find(masaId)
                ?? throw new IsKuraliException("Masa bulunamadı.");

            if (masa.DoluMu)
                throw new IsKuraliException("Dolu bir masa silinemez. Önce oturumu kapatın.");

            if (context.Oturumlar.Any(o => o.MasaId == masaId))
                throw new IsKuraliException("Bu masanın geçmiş oturumları olduğu için silinemez.");

            if (context.Rezervasyonlar.Any(r => r.MasaId == masaId && !r.Geldi && r.Bitis > DateTime.Now))
                throw new IsKuraliException("Bekleyen rezervasyonu olan masa silinemez.");

            new Repository<Masa>(context).Sil(masa);
        }

        private static void Dogrula(Masa masa)
        {
            if (string.IsNullOrWhiteSpace(masa.Ad))
                throw new IsKuraliException("Masa adı boş olamaz.");
        }
    }
}
