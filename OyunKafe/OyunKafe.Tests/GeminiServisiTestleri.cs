using System.Net;
using OyunKafe.Business;
using OyunKafe.Business.YapayZeka;

namespace OyunKafe.Tests
{
    // Gercek servise istek gonderilmez; yanitlar sahte bir HttpClient ile verilir
    public class GeminiServisiTestleri
    {
        private const string BasariliYanit =
            "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Merhaba\"}]}}]}";

        private sealed class SahteSunucu : HttpMessageHandler
        {
            private readonly Queue<HttpStatusCode> _kodlar;

            public List<string> Istekler { get; } = new List<string>();

            public SahteSunucu(params HttpStatusCode[] kodlar)
            {
                _kodlar = new Queue<HttpStatusCode>(kodlar);
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
            {
                Istekler.Add(istek.RequestUri!.ToString());
                HttpStatusCode kod = _kodlar.Dequeue();
                return Task.FromResult(new HttpResponseMessage(kod)
                {
                    Content = new StringContent(kod == HttpStatusCode.OK ? BasariliYanit : "{}")
                });
            }
        }

        public GeminiServisiTestleri()
        {
            // Yalnizca bu test surecinde gecerli, gercek olmayan bir deger
            Environment.SetEnvironmentVariable(GeminiServisi.AnahtarDegiskeni, "test-anahtari");
        }

        [Fact]
        public async Task ServisYogunsa_YedekModelDenenir()
        {
            var sunucu = new SahteSunucu(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);
            var servis = new GeminiServisi(new HttpClient(sunucu));

            string yanit = await servis.YanitAlAsync("talimat", "soru");

            Assert.Equal("Merhaba", yanit);
            Assert.Equal(2, sunucu.Istekler.Count);
            Assert.NotEqual(sunucu.Istekler[0], sunucu.Istekler[1]);
        }

        [Fact]
        public async Task AnahtarGecersizse_YedekModelDenenmez()
        {
            var sunucu = new SahteSunucu(HttpStatusCode.Unauthorized);
            var servis = new GeminiServisi(new HttpClient(sunucu));

            await Assert.ThrowsAsync<IsKuraliException>(() => servis.YanitAlAsync("talimat", "soru"));

            Assert.Single(sunucu.Istekler);
        }

        [Fact]
        public async Task ButunModellerYogunsa_AnlasilirHataVerilir()
        {
            var sunucu = new SahteSunucu(HttpStatusCode.ServiceUnavailable, HttpStatusCode.ServiceUnavailable);
            var servis = new GeminiServisi(new HttpClient(sunucu));

            var hata = await Assert.ThrowsAsync<IsKuraliException>(() => servis.YanitAlAsync("talimat", "soru"));

            Assert.Contains("yoğun", hata.Message);
        }
    }
}
