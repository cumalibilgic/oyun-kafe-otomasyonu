using OyunKafe.Business;
using OyunKafe.DataAccess;
using OyunKafe.Entities;

namespace OyunKafe.Tests
{
    public class OturumServisiTestleri : VeritabaniTesti
    {
        private const int Pc1 = 1;
        private const int Ps1 = 5;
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

            Oturum kapanan = _servis.Kapat(oturumId, OdemeTuru.Nakit);

            // 2 saat x 40 TL; testin kendi suresi icin kucuk bir pay birakilir
            Assert.InRange(kapanan.MasaUcreti, 80m, 80.5m);
            Assert.Equal(kapanan.MasaUcreti + 70m, kapanan.ToplamUcret);
            Assert.Null(_servis.AktifOturumGetir(Pc1));
            Assert.False(new MasaServisi().TumunuGetir().Single(m => m.Id == Pc1).DoluMu);
            Assert.Throws<IsKuraliException>(() => _servis.Kapat(oturumId, OdemeTuru.Nakit));
            Assert.Throws<IsKuraliException>(() => _servis.SiparisEkle(oturumId, Kola, 1));
        }

        [Fact]
        public void MasaDegistir_OturumuSiparisleriyleTasir()
        {
            int oturumId = _servis.Baslat(Pc1).Id;
            _servis.SiparisEkle(oturumId, Kola, 2);

            _servis.MasaDegistir(oturumId, Ps1);

            Assert.Null(_servis.AktifOturumGetir(Pc1));
            Oturum tasinan = _servis.AktifOturumGetir(Ps1)!;
            Assert.Equal(oturumId, tasinan.Id);
            Assert.NotNull(tasinan.MasayaGecisZamani);
            Assert.Equal(2, tasinan.Siparisler.Single().Adet);

            var masalar = new MasaServisi().TumunuGetir();
            Assert.False(masalar.Single(m => m.Id == Pc1).DoluMu);
            Assert.True(masalar.Single(m => m.Id == Ps1).DoluMu);
        }

        [Fact]
        public void MasaDegistir_DoluMasayaVeyaKapaliOturumdaCalismaz()
        {
            int oturumId = _servis.Baslat(Pc1).Id;
            _servis.Baslat(Ps1);
            Assert.Throws<IsKuraliException>(() => _servis.MasaDegistir(oturumId, Ps1));
            Assert.Throws<IsKuraliException>(() => _servis.MasaDegistir(oturumId, Pc1));

            _servis.Kapat(oturumId, OdemeTuru.Nakit);
            Assert.Throws<IsKuraliException>(() => _servis.MasaDegistir(oturumId, 2));
        }

        [Fact]
        public void Kapat_OdemeTurunuVeGosterilenTutariKaydeder()
        {
            int oturumId = _servis.Baslat(Pc1).Id;
            Oturum acik = _servis.AktifOturumGetir(Pc1)!;
            DateTime an = DateTime.Now;

            _servis.Kapat(oturumId, OdemeTuru.Kart, an);

            Oturum kayit = _servis.GunlukOturumlar(acik.BaslangicZamani).Single();
            Assert.Equal(OdemeTuru.Kart, kayit.Odeme);
            Assert.Equal(an, kayit.BitisZamani);
            Assert.Equal(acik.MasaUcretiHesapla(an), kayit.MasaUcreti);
        }

        [Fact]
        public void Kapat_FisIcinGerekenBilgileriDondurur()
        {
            int oturumId = _servis.Baslat(Pc1, musteriId: 1).Id;
            _servis.SiparisEkle(oturumId, Kola, 2);

            Oturum kapanan = _servis.Kapat(oturumId, OdemeTuru.Nakit);

            Assert.Equal("PC-1", kapanan.Masa.Ad);
            Assert.Equal("Ahmet Yılmaz", kapanan.Musteri?.AdSoyad);
            Assert.Equal("Kola", kapanan.Siparisler.Single().Urun.Ad);
        }

        [Fact]
        public void Kapat_GecersizBitisZamaniniReddeder()
        {
            int oturumId = _servis.Baslat(Pc1).Id;
            Assert.Throws<IsKuraliException>(() =>
                _servis.Kapat(oturumId, OdemeTuru.Nakit, DateTime.Now.AddHours(1)));
            Assert.Throws<IsKuraliException>(() =>
                _servis.Kapat(oturumId, OdemeTuru.Nakit, DateTime.Now.AddHours(-1)));
            Assert.NotNull(_servis.AktifOturumGetir(Pc1));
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
