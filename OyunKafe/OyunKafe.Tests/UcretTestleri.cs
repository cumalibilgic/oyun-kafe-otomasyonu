using OyunKafe.Entities;

namespace OyunKafe.Tests
{
    public class UcretTestleri
    {
        [Fact]
        public void PcMasa_SaatlikUcretUzerindenHesaplar()
        {
            Masa masa = new PcMasa { SaatlikUcret = 40 };
            Assert.Equal(60m, masa.UcretHesapla(TimeSpan.FromMinutes(90)));
        }

        [Theory]
        [InlineData(1, 160)]
        [InlineData(2, 160)]
        [InlineData(3, 200)]
        [InlineData(4, 240)]
        public void PlayStationMasa_IkidenFazlaKolIcinEkUcretAlir(int kol, int beklenen)
        {
            Masa masa = new PlayStationMasa { SaatlikUcret = 80, EkKolUcreti = 20, KolSayisi = kol };
            Assert.Equal(beklenen, masa.UcretHesapla(TimeSpan.FromHours(2)));
        }

        [Fact]
        public void AcikOturum_AnlikUcretiGosterir_KapaliOturum_KesinUcreti()
        {
            var oturum = new Oturum
            {
                Masa = new PcMasa { SaatlikUcret = 40 },
                BaslangicZamani = DateTime.Now.AddHours(-1)
            };
            Assert.InRange(oturum.GuncelMasaUcreti, 40m, 40.5m);

            oturum.MasaUcreti = 55;
            oturum.BitisZamani = DateTime.Now;
            Assert.Equal(55m, oturum.GuncelMasaUcreti);
        }

        [Fact]
        public void MasaDegisince_HerMasaKendiTarifesiyleHesaplanir()
        {
            var baslangic = new DateTime(2026, 12, 1, 10, 0, 0);
            var oturum = new Oturum
            {
                Masa = new PcMasa { SaatlikUcret = 40 },
                BaslangicZamani = baslangic
            };

            oturum.MasaDegistir(new PlayStationMasa { SaatlikUcret = 80, KolSayisi = 2 }, baslangic.AddHours(1));
            Assert.Equal(40m + 160m, oturum.MasaUcretiHesapla(baslangic.AddHours(3)));

            // Ikinci transferde de onceki ucretler korunur
            oturum.MasaDegistir(new PcMasa { SaatlikUcret = 50 }, baslangic.AddHours(3));
            Assert.Equal(40m + 160m + 50m, oturum.MasaUcretiHesapla(baslangic.AddHours(4)));
        }

        [Fact]
        public void GecersizDegerler_Reddedilir()
        {
            Assert.Throws<ArgumentException>(() => new PcMasa { SaatlikUcret = 0 });
            Assert.Throws<ArgumentException>(() => new PlayStationMasa { KolSayisi = 5 });
            Assert.Throws<ArgumentException>(() => new Urun { Fiyat = 0 });
            Assert.Throws<ArgumentException>(() => new Urun { StokAdedi = -1 });
        }
    }
}
