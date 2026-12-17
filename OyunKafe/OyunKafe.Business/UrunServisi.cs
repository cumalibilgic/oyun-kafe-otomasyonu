using OyunKafe.DataAccess;
using OyunKafe.Entities;

namespace OyunKafe.Business
{
    public class UrunServisi
    {
        public List<Urun> TumunuGetir()
        {
            using var context = new OyunKafeContext();
            return context.Urunler.OrderBy(u => u.Kategori).ThenBy(u => u.Ad).ToList();
        }

        public void Ekle(Urun urun)
        {
            Dogrula(urun);

            using var context = new OyunKafeContext();
            if (context.Urunler.Any(u => u.Ad == urun.Ad))
                throw new IsKuraliException($"'{urun.Ad}' adında bir ürün zaten var.");

            new Repository<Urun>(context).Ekle(urun);
        }

        public void Guncelle(Urun urun)
        {
            Dogrula(urun);

            using var context = new OyunKafeContext();
            if (context.Urunler.Any(u => u.Ad == urun.Ad && u.Id != urun.Id))
                throw new IsKuraliException($"'{urun.Ad}' adında başka bir ürün var.");

            new Repository<Urun>(context).Guncelle(urun);
        }

        public void Sil(int urunId)
        {
            using var context = new OyunKafeContext();
            var urun = context.Urunler.Find(urunId)
                ?? throw new IsKuraliException("Ürün bulunamadı.");

            if (context.OturumUrunleri.Any(s => s.UrunId == urunId))
                throw new IsKuraliException("Bu ürün geçmiş siparişlerde kullanıldığı için silinemez.");

            new Repository<Urun>(context).Sil(urun);
        }

        public void StokEkle(int urunId, int adet)
        {
            if (adet <= 0)
                throw new IsKuraliException("Eklenecek stok adedi 0'dan büyük olmalıdır.");

            using var context = new OyunKafeContext();
            var urun = context.Urunler.Find(urunId)
                ?? throw new IsKuraliException("Ürün bulunamadı.");

            urun.StokAdedi += adet;
            context.SaveChanges();
        }

        private static void Dogrula(Urun urun)
        {
            if (string.IsNullOrWhiteSpace(urun.Ad))
                throw new IsKuraliException("Ürün adı boş olamaz.");

            if (string.IsNullOrWhiteSpace(urun.Kategori))
                throw new IsKuraliException("Ürün kategorisi boş olamaz.");
        }
    }
}
