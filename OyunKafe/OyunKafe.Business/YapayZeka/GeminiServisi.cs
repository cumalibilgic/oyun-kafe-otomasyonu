using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace OyunKafe.Business.YapayZeka
{
    // Google Gemini API'sini HttpClient ile (REST) kullanan yapay zeka servisi.
    // API anahtari koda veya repoya yazilmaz; GEMINI_API_KEY ortam degiskeninden okunur.
    public class GeminiServisi : IYapayZekaServisi
    {
        public const string AnahtarDegiskeni = "GEMINI_API_KEY";

        // Ilk model yogunsa veya zamaninda yanit vermezse siradaki denenir
        private static readonly string[] Modeller = { "gemini-3.6-flash", "gemini-3.5-flash-lite" };
        private static readonly TimeSpan DenemeSuresi = TimeSpan.FromSeconds(10);
        private static readonly TimeSpan SonDenemeSuresi = TimeSpan.FromSeconds(40);

        private const string AdresSablonu =
            "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";

        // HttpClient her istekte yeniden olusturulmaz; tek ornek paylasilir
        private static readonly HttpClient OrtakHttp = new HttpClient();

        private readonly HttpClient _http;

        // Testlerde sahte bir HttpClient verilebilir
        public GeminiServisi(HttpClient? http = null)
        {
            _http = http ?? OrtakHttp;
        }

        public string Ad => "Gemini";

        public bool HazirMi => !string.IsNullOrWhiteSpace(AnahtariOku());

        private static string? AnahtariOku() => Environment.GetEnvironmentVariable(AnahtarDegiskeni);

        public async Task<string> YanitAlAsync(string sistemTalimati, string mesaj)
        {
            string? anahtar = AnahtariOku();
            if (string.IsNullOrWhiteSpace(anahtar))
                throw new IsKuraliException(
                    $"Yapay zeka özelliği için '{AnahtarDegiskeni}' ortam değişkeni tanımlı değil.\n" +
                    "Kurulum adımları için README dosyasına bakın.");

            var govde = new
            {
                systemInstruction = new { parts = new[] { new { text = sistemTalimati } } },
                contents = new[] { new { role = "user", parts = new[] { new { text = mesaj } } } }
            };

            string hata = string.Empty;
            foreach (string model in Modeller)
            {
                using var istek = new HttpRequestMessage(HttpMethod.Post, string.Format(AdresSablonu, model))
                {
                    Content = JsonContent.Create(govde)
                };
                // Anahtar URL'ye degil basliga konur; boylece loglarda gorunmez
                istek.Headers.Add("x-goog-api-key", anahtar);

                using var sure = new CancellationTokenSource(model == Modeller[^1] ? SonDenemeSuresi : DenemeSuresi);
                try
                {
                    using HttpResponseMessage yanit = await _http.SendAsync(istek, sure.Token);
                    string icerik = await yanit.Content.ReadAsStringAsync(sure.Token);

                    if (yanit.IsSuccessStatusCode)
                        return MetniAyikla(icerik);

                    hata = HataMesaji(yanit.StatusCode, icerik, model);
                    if (!BaskaModelDenenirMi(yanit.StatusCode))
                        break;
                }
                catch (HttpRequestException)
                {
                    hata = "Yapay zeka servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.";
                }
                catch (OperationCanceledException)
                {
                    hata = "Yapay zeka isteği zaman aşımına uğradı. Biraz sonra tekrar deneyin.";
                }
            }

            throw new IsKuraliException(hata);
        }

        // Anahtar hatasi gibi durumlarda baska model denemek sonucu degistirmez
        private static bool BaskaModelDenenirMi(HttpStatusCode kod) =>
            kod == HttpStatusCode.TooManyRequests || kod == HttpStatusCode.NotFound || (int)kod >= 500;

        // Yanit bicimi: { "candidates": [ { "content": { "parts": [ { "text": "..." } ] } } ] }
        private static string MetniAyikla(string json)
        {
            JsonNode? kok;
            try
            {
                kok = JsonNode.Parse(json);
            }
            catch (JsonException)
            {
                throw new IsKuraliException("Yapay zeka servisinden anlaşılamayan bir yanıt geldi.");
            }

            JsonArray? parcalar = kok?["candidates"]?[0]?["content"]?["parts"]?.AsArray();
            if (parcalar == null)
            {
                string? engel = kok?["promptFeedback"]?["blockReason"]?.GetValue<string>();
                throw new IsKuraliException(engel != null
                    ? "Yapay zeka bu isteği yanıtlamayı reddetti."
                    : "Yapay zeka boş bir yanıt döndürdü.");
            }

            string metin = string.Join("", parcalar
                .Select(p => p?["text"]?.GetValue<string>())
                .Where(t => t != null)).Trim();

            return metin.Length > 0 ? metin : "Yapay zeka boş bir yanıt döndürdü.";
        }

        private static string HataMesaji(HttpStatusCode kod, string icerik, string model)
        {
            switch (kod)
            {
                case HttpStatusCode.BadRequest when icerik.Contains("API_KEY_INVALID") || icerik.Contains("API key not valid"):
                case HttpStatusCode.Unauthorized:
                case HttpStatusCode.Forbidden:
                    return "API anahtarı geçersiz veya yetkisiz. Lütfen anahtarınızı kontrol edin.";
                case HttpStatusCode.TooManyRequests:
                    return "Ücretsiz kullanım kotası doldu veya çok fazla istek gönderildi. Biraz bekleyip tekrar deneyin.";
                case HttpStatusCode.NotFound:
                    return $"'{model}' modeli bulunamadı.";
                case HttpStatusCode.ServiceUnavailable:
                    return "Yapay zeka servisi şu anda yoğun. Biraz sonra tekrar deneyin.";
                default:
                    return $"Yapay zeka servisi hata döndürdü ({(int)kod}).";
            }
        }
    }
}
