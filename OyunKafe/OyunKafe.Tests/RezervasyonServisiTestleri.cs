using OyunKafe.Business;
using OyunKafe.Entities;

namespace OyunKafe.Tests
{
    public class RezervasyonServisiTestleri : VeritabaniTesti
    {
        private static readonly DateTime Yarin = DateTime.Today.AddDays(1).AddHours(14);

        private readonly RezervasyonServisi _servis = new RezervasyonServisi();

        private static Rezervasyon Yeni(DateTime baslangic, int sure = 60, int masaId = 1, int musteriId = 1)
        {
            var rezervasyon = new Rezervasyon { MasaId = masaId, MusteriId = musteriId };
            rezervasyon.ZamanBelirle(baslangic, sure);
            return rezervasyon;
        }

        [Theory]
        [InlineData(-30, 60)]  // sonu cakisiyor
        [InlineData(30, 60)]   // basi cakisiyor
        [InlineData(15, 30)]   // icinde kaliyor
        [InlineData(-30, 120)] // tamamen kapsiyor
        public void CakisanRezervasyon_Reddedilir(int dakikaFarki, int sure)
        {
            _servis.Ekle(Yeni(Yarin));
            Assert.Throws<IsKuraliException>(() => _servis.Ekle(Yeni(Yarin.AddMinutes(dakikaFarki), sure)));
        }

        [Fact]
        public void ArdArdaVeyaBaskaMasadaki_Rezervasyon_KabulEdilir()
        {
            _servis.Ekle(Yeni(Yarin));
            _servis.Ekle(Yeni(Yarin.AddMinutes(60)));
            _servis.Ekle(Yeni(Yarin, masaId: 2));
            Assert.Equal(3, _servis.TumunuGetir().Count);
        }

        [Fact]
        public void Guncelleme_KendisiyleCakismaz()
        {
            Rezervasyon rezervasyon = Yeni(Yarin);
            _servis.Ekle(rezervasyon);
            rezervasyon.ZamanBelirle(Yarin.AddMinutes(30), 90);
            _servis.Guncelle(rezervasyon);
            Assert.Equal(90, _servis.TumunuGetir().Single().SureDakika);
        }

        [Fact]
        public void GecmisZamanVeGecersizSure_Reddedilir()
        {
            Assert.Throws<IsKuraliException>(() => _servis.Ekle(Yeni(DateTime.Now.AddMinutes(-1))));
            Assert.Throws<ArgumentException>(() => Yeni(Yarin, sure: 10));
            Assert.Throws<ArgumentException>(() => Yeni(Yarin, sure: 600));
        }

        [Fact]
        public void RezerveMasaya_YalnizcaRezervasyonSahibiOturabilir()
        {
            var oturumlar = new OturumServisi();
            _servis.Ekle(Yeni(DateTime.Now.AddMinutes(20)));
            int baskaOturum = oturumlar.Baslat(2, musteriId: 2).Id;

            Assert.Throws<IsKuraliException>(() => oturumlar.Baslat(1));
            Assert.Throws<IsKuraliException>(() => oturumlar.Baslat(1, musteriId: 2));
            Assert.Throws<IsKuraliException>(() => oturumlar.MasaDegistir(baskaOturum, 1));

            oturumlar.Baslat(1, musteriId: 1);
            Rezervasyon rezervasyon = _servis.TumunuGetir().Single();
            Assert.True(rezervasyon.Geldi);
            Assert.Throws<IsKuraliException>(() => _servis.Guncelle(rezervasyon));
        }

        [Fact]
        public void IleriSaattekiRezervasyon_MasayiSimdidenTutmaz()
        {
            _servis.Ekle(Yeni(DateTime.Now.AddMinutes(45)));
            new OturumServisi().Baslat(1);
            Assert.False(_servis.TumunuGetir().Single().Geldi);
        }

        [Fact]
        public void BekleyenRezervasyon_MasaVeMusteriSilinmesiniEngeller()
        {
            Rezervasyon rezervasyon = Yeni(Yarin);
            _servis.Ekle(rezervasyon);
            Assert.Throws<IsKuraliException>(() => new MasaServisi().Sil(1));
            Assert.Throws<IsKuraliException>(() => new MusteriServisi().Sil(1));

            _servis.Sil(rezervasyon.Id);
            new MasaServisi().Sil(1);
            new MusteriServisi().Sil(1);
        }
    }
}
