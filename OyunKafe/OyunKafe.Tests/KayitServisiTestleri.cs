using OyunKafe.Business;
using OyunKafe.Entities;

namespace OyunKafe.Tests
{
    public class KayitServisiTestleri : VeritabaniTesti
    {
        [Fact]
        public void Urun_BaskaUrununAdiylaEklenemezVeGuncellenemez()
        {
            var servis = new UrunServisi();
            Assert.Throws<IsKuraliException>(() =>
                servis.Ekle(new Urun { Ad = "Kola", Kategori = "İçecek", Fiyat = 10 }));

            Urun su = servis.TumunuGetir().Single(u => u.Ad == "Su");
            su.Ad = "Kola";
            Assert.Throws<IsKuraliException>(() => servis.Guncelle(su));
        }

        [Fact]
        public void Urun_KendiAdiylaGuncellenebilir()
        {
            var servis = new UrunServisi();
            Urun su = servis.TumunuGetir().Single(u => u.Ad == "Su");
            su.Fiyat = 12;
            servis.Guncelle(su);
            Assert.Equal(12m, servis.TumunuGetir().Single(u => u.Ad == "Su").Fiyat);
        }

        [Fact]
        public void DoluVeyaGecmisiOlanMasa_Silinemez()
        {
            var oturumlar = new OturumServisi();
            var masalar = new MasaServisi();

            int oturumId = oturumlar.Baslat(1).Id;
            Assert.Throws<IsKuraliException>(() => masalar.Sil(1));
            oturumlar.Kapat(oturumId, OdemeTuru.Nakit);
            Assert.Throws<IsKuraliException>(() => masalar.Sil(1));

            masalar.Sil(2);
            Assert.DoesNotContain(masalar.TumunuGetir(), m => m.Id == 2);
        }

        [Fact]
        public void MusteriSilinince_OturumuMisafirOlarakKalir()
        {
            var oturumlar = new OturumServisi();
            oturumlar.Baslat(1, musteriId: 1);
            new MusteriServisi().Sil(1);

            Oturum? oturum = oturumlar.AktifOturumGetir(1);
            Assert.NotNull(oturum);
            Assert.Null(oturum.MusteriId);
        }
    }
}
