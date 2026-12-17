using OyunKafe.Business;
using OyunKafe.Business.YapayZeka;
using OyunKafe.Entities;

namespace OyunKafe.Tests
{
    public class RaporAsistaniTestleri
    {
        // Internete cikmadan test edebilmek icin gonderilen mesaji saklayan sahte servis
        private class SahteServis : IYapayZekaServisi
        {
            public string Ad => "Sahte";
            public bool HazirMi => true;
            public string SonMesaj { get; private set; } = string.Empty;

            public Task<string> YanitAlAsync(string sistemTalimati, string mesaj)
            {
                SonMesaj = mesaj;
                return Task.FromResult("tamam");
            }
        }

        [Fact]
        public async Task Mesaj_OturumVerisiniIcerir_MusteriAdiniIcermez()
        {
            var servis = new SahteServis();
            var oturum = new Oturum
            {
                Masa = new PcMasa { Ad = "PC-1", SaatlikUcret = 40 },
                Musteri = new Musteri { AdSoyad = "Ahmet Yılmaz", Telefon = "0555 111 22 33" },
                BaslangicZamani = new DateTime(2026, 12, 1, 10, 0, 0),
                BitisZamani = new DateTime(2026, 12, 1, 12, 0, 0),
                MasaUcreti = 80,
                Odeme = OdemeTuru.Kart
            };

            await new RaporAsistani(servis).SorAsync(
                new DateTime(2026, 12, 1), new[] { oturum }, Array.Empty<Urun>(), "Nasıl geçti?");

            Assert.Contains("PC-1", servis.SonMesaj);
            Assert.Contains("80,00 TL", servis.SonMesaj);
            Assert.Contains("KART ÖDEME: 80,00 TL", servis.SonMesaj);
            Assert.Contains("Nasıl geçti?", servis.SonMesaj);
            Assert.DoesNotContain("Ahmet", servis.SonMesaj);
            Assert.DoesNotContain("0555", servis.SonMesaj);
        }

        [Fact]
        public async Task OturumYoksa_IstekGonderilmez()
        {
            var servis = new SahteServis();
            await Assert.ThrowsAsync<IsKuraliException>(() => new RaporAsistani(servis).SorAsync(
                DateTime.Today, Array.Empty<Oturum>(), Array.Empty<Urun>(), ""));
            Assert.Empty(servis.SonMesaj);
        }
    }
}
