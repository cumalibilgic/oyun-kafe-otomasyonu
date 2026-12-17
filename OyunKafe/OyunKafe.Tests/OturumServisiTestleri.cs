using OyunKafe.Business;
using OyunKafe.DataAccess;
using OyunKafe.Entities;

namespace OyunKafe.Tests
{
    public class OturumServisiTestleri : VeritabaniTesti
    {
        private const int Pc1 = 1;
        private const int Kola = 3; // fiyat 35, stok 60

        private readonly OturumServisi _servis = new OturumServisi();

        private static int Stok(int urunId) =>
            new UrunServisi().TumunuGetir().Single(u => u.Id == urunId).StokAdedi;

        [Fact]
        public void DoluMasaya_IkinciOturumAcilamaz()
        {
            _servis.Baslat(Pc1);
            Assert.Throws<IsKuraliException>(() => _servis.Baslat(Pc1));
        }

        [Fact]
        public void Siparis_StoktanDuser_SilinenSiparisStogaDoner()
        {
            Oturum oturum = _servis.Baslat(Pc1);

            _servis.SiparisEkle(oturum.Id, Kola, 5);
            Assert.Equal(55, Stok(Kola));

            int siparisId = _servis.AktifOturumGetir(Pc1)!.Siparisler.Single().Id;
            _servis.SiparisSil(siparisId);
            Assert.Equal(60, Stok(Kola));
        }

        [Fact]
        public void YetersizStok_SiparisiEngellerVeStoguDegistirmez()
        {
            Oturum oturum = _servis.Baslat(Pc1);
            Assert.Throws<IsKuraliException>(() => _servis.SiparisEkle(oturum.Id, Kola, 61));
            Assert.Equal(60, Stok(Kola));
        }

        [Fact]
        public void Kapat_UcretiHesaplarVeMasayiBosaltir()
        {
            int oturumId = _servis.Baslat(Pc1).Id;
            _servis.SiparisEkle(oturumId, Kola, 2);
            using (var context = new OyunKafeContext())
            {
                context.Oturumlar.Find(oturumId)!.BaslangicZamani = DateTime.Now.AddHours(-2);
                context.SaveChanges();
            }

            Oturum kapanan = _servis.Kapat(oturumId);

            // 2 saat x 40 TL; testin kendi suresi icin kucuk bir pay birakilir
            Assert.InRange(kapanan.MasaUcreti, 80m, 80.5m);
            Assert.Equal(kapanan.MasaUcreti + 70m, kapanan.ToplamUcret);
            Assert.Null(_servis.AktifOturumGetir(Pc1));
            Assert.False(new MasaServisi().TumunuGetir().Single(m => m.Id == Pc1).DoluMu);
            Assert.Throws<IsKuraliException>(() => _servis.Kapat(oturumId));
            Assert.Throws<IsKuraliException>(() => _servis.SiparisEkle(oturumId, Kola, 1));
        }

        [Fact]
        public void FiyatDegisince_EskiSiparisinTutariDegismez()
        {
            Oturum oturum = _servis.Baslat(Pc1);
            _servis.SiparisEkle(oturum.Id, Kola, 1);

            var urunServisi = new UrunServisi();
            Urun kola = urunServisi.TumunuGetir().Single(u => u.Id == Kola);
            kola.Fiyat = 99;
            urunServisi.Guncelle(kola);

            Assert.Equal(35m, _servis.AktifOturumGetir(Pc1)!.Siparisler.Single().Tutar);
        }
    }
}
