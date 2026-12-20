using Microsoft.EntityFrameworkCore;
using OyunKafe.DataAccess;
using OyunKafe.Entities;

namespace OyunKafe.Business
{
    public class OturumServisi
    {
        // Bos bir masada yeni oturum acar ve masayi "dolu" yapar
        public Oturum Baslat(int masaId, int? musteriId = null)
        {
            using var context = new OyunKafeContext();
            var masa = context.Masalar.Find(masaId)
                ?? throw new IsKuraliException("Masa bulunamadı.");

            if (masa.DoluMu)
                throw new IsKuraliException($"{masa.Ad} zaten dolu.");

            RezervasyonuKontrolEt(context, masa, musteriId);

            var oturum = new Oturum
            {
                MasaId = masaId,
                MusteriId = musteriId,
                BaslangicZamani = DateTime.Now
            };

            context.Oturumlar.Add(oturum);
            masa.DoluMu = true;
            context.SaveChanges();

            return oturum;
        }

        // Masa rezerve ise yalnizca rezervasyon sahibi oturabilir; oturunca rezervasyon "geldi" olur
        private static void RezervasyonuKontrolEt(OyunKafeContext context, Masa masa, int? musteriId)
        {
            DateTime simdi = DateTime.Now;
            var rezervasyon = context.Rezervasyonlar
                .Include(r => r.Musteri)
                .Where(r => r.MasaId == masa.Id && !r.Geldi && r.Bitis > simdi)
                .OrderBy(r => r.Baslangic)
                .FirstOrDefault();

            if (rezervasyon == null || !rezervasyon.MasayiTutuyorMu(simdi))
                return;

            if (rezervasyon.MusteriId != musteriId)
                throw new IsKuraliException(
                    $"{masa.Ad} saat {rezervasyon.Baslangic:HH:mm} için {rezervasyon.Musteri.AdSoyad} adına rezerve.\n" +
                    "Müşteri geldiyse müşteri olarak onu seçin, gelmeyecekse rezervasyonu silin.");

            rezervasyon.Geldi = true;
        }

        // Masadaki acik oturumu siparisleriyle birlikte getirir (masa bossa null)
        public Oturum? AktifOturumGetir(int masaId)
        {
            using var context = new OyunKafeContext();
            return context.Oturumlar
                .Include(o => o.Masa)
                .Include(o => o.Musteri)
                .Include(o => o.Siparisler).ThenInclude(s => s.Urun)
                .FirstOrDefault(o => o.MasaId == masaId && o.BitisZamani == null);
        }

        // Tum masalardaki acik oturumlar (ana ekrandaki masa kartlari icin)
        public List<Oturum> AktifOturumlar()
        {
            using var context = new OyunKafeContext();
            return context.Oturumlar
                .Include(o => o.Masa)
                .Include(o => o.Siparisler)
                .Where(o => o.BitisZamani == null)
                .ToList();
        }

        // Acik oturuma urun ekler, stoktan duser
        public void SiparisEkle(int oturumId, int urunId, int adet)
        {
            if (adet <= 0)
                throw new IsKuraliException("Adet 0'dan büyük olmalıdır.");

            using var context = new OyunKafeContext();
            var oturum = context.Oturumlar.Find(oturumId)
                ?? throw new IsKuraliException("Oturum bulunamadı.");

            if (oturum.BitisZamani != null)
                throw new IsKuraliException("Kapanmış bir oturuma sipariş eklenemez.");

            var urun = context.Urunler.Find(urunId)
                ?? throw new IsKuraliException("Ürün bulunamadı.");

            if (urun.StokAdedi < adet)
                throw new IsKuraliException($"Yetersiz stok. {urun.Ad} için kalan: {urun.StokAdedi}");

            urun.StokAdedi -= adet;

            context.OturumUrunleri.Add(new OturumUrun
            {
                OturumId = oturumId,
                UrunId = urunId,
                Adet = adet,
                BirimFiyat = urun.Fiyat
            });

            context.SaveChanges();
        }

        // Yanlis girilen siparisi siler, urunu stoga geri koyar
        public void SiparisSil(int siparisId)
        {
            using var context = new OyunKafeContext();
            var siparis = context.OturumUrunleri
                .Include(s => s.Oturum)
                .Include(s => s.Urun)
                .FirstOrDefault(s => s.Id == siparisId)
                ?? throw new IsKuraliException("Sipariş bulunamadı.");

            if (siparis.Oturum.BitisZamani != null)
                throw new IsKuraliException("Kapanmış oturumun siparişi silinemez.");

            siparis.Urun.StokAdedi += siparis.Adet;
            context.OturumUrunleri.Remove(siparis);
            context.SaveChanges();
        }

        // Acik oturumu siparisleriyle birlikte bos bir masaya tasir
        public void MasaDegistir(int oturumId, int yeniMasaId)
        {
            using var context = new OyunKafeContext();
            var oturum = context.Oturumlar
                .Include(o => o.Masa)
                .FirstOrDefault(o => o.Id == oturumId)
                ?? throw new IsKuraliException("Oturum bulunamadı.");

            if (!oturum.AktifMi)
                throw new IsKuraliException("Kapanmış bir oturum taşınamaz.");

            var yeniMasa = context.Masalar.Find(yeniMasaId)
                ?? throw new IsKuraliException("Masa bulunamadı.");

            if (yeniMasa.DoluMu)
                throw new IsKuraliException($"{yeniMasa.Ad} dolu. Oturum yalnızca boş bir masaya taşınabilir.");

            RezervasyonuKontrolEt(context, yeniMasa, oturum.MusteriId);

            oturum.Masa.DoluMu = false;
            yeniMasa.DoluMu = true;
            oturum.MasaDegistir(yeniMasa, DateTime.Now);
            context.SaveChanges();
        }

        // Oturumu kapatir, ucreti hesaplar ve masayi bosaltir.
        // "an" verilirse hesap o ana gore kesilir (hesap penceresinde gosterilen tutar degismesin diye)
        public Oturum Kapat(int oturumId, OdemeTuru odeme, DateTime? an = null)
        {
            using var context = new OyunKafeContext();
            var oturum = context.Oturumlar
                .Include(o => o.Masa)
                .Include(o => o.Musteri)
                .Include(o => o.Siparisler).ThenInclude(s => s.Urun)
                .FirstOrDefault(o => o.Id == oturumId)
                ?? throw new IsKuraliException("Oturum bulunamadı.");

            if (!oturum.AktifMi)
                throw new IsKuraliException("Bu oturum zaten kapatılmış.");

            DateTime bitis = an ?? DateTime.Now;
            if (bitis > DateTime.Now || bitis < (oturum.MasayaGecisZamani ?? oturum.BaslangicZamani))
                throw new IsKuraliException("Oturumun bitiş zamanı geçersiz.");

            oturum.MasaUcreti = oturum.MasaUcretiHesapla(bitis);
            oturum.BitisZamani = bitis;
            oturum.Odeme = odeme;

            oturum.Masa.DoluMu = false;
            context.SaveChanges();

            return oturum;
        }

        // Belirli bir gunde baslayan tum oturumlar (rapor ekrani icin)
        public List<Oturum> GunlukOturumlar(DateTime gun)
        {
            DateTime baslangic = gun.Date;
            DateTime bitis = baslangic.AddDays(1);

            using var context = new OyunKafeContext();
            return context.Oturumlar
                .Include(o => o.Masa)
                .Include(o => o.Musteri)
                .Include(o => o.Siparisler).ThenInclude(s => s.Urun)
                .Where(o => o.BaslangicZamani >= baslangic && o.BaslangicZamani < bitis)
                .OrderBy(o => o.BaslangicZamani)
                .ToList();
        }
    }
}
