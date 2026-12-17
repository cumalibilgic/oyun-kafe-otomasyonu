using System.Globalization;
using System.Text;
using OyunKafe.Entities;

namespace OyunKafe.Business.YapayZeka
{
    // Gunluk isletme verisini metne cevirip yapay zekaya soru soran asistan.
    // Hangi yapay zeka servisinin kullanilacagi disaridan verilir (bagimlilik enjeksiyonu),
    // bu sinif sadece IYapayZekaServisi arayuzunu bilir.
    public class RaporAsistani
    {
        public const string VarsayilanSoru =
            "Bugünü kısaca özetle: toplam gelir, en yoğun masalar, en çok satan ürünler. " +
            "Ardından işletme için 2-3 somut öneri ver.";

        private const string SistemTalimati =
            "Sen bir oyun kafenin (PC ve PlayStation masaları olan) işletme asistanısın. " +
            "Sana o güne ait oturum, sipariş ve stok verileri verilecek. " +
            "Yalnızca verilen verilere dayanarak Türkçe yanıt ver; veride olmayan bilgiyi uydurma. " +
            "Yanıtın kısa olsun (en fazla 12 satır). Düz metin yaz: Markdown, başlık işareti (#) veya kalın yazı (**) kullanma; " +
            "madde gerekiyorsa satır başında '-' kullan. Para birimi Türk lirasıdır (TL).";

        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private readonly IYapayZekaServisi _servis;

        public RaporAsistani(IYapayZekaServisi servis)
        {
            _servis = servis;
        }

        public string ServisAdi => _servis.Ad;

        public bool HazirMi => _servis.HazirMi;

        public Task<string> SorAsync(DateTime gun, IReadOnlyList<Oturum> oturumlar, IReadOnlyList<Urun> urunler, string soru)
        {
            if (string.IsNullOrWhiteSpace(soru))
                soru = VarsayilanSoru;

            if (oturumlar.Count == 0)
                throw new IsKuraliException("Seçilen günde hiç oturum yok; yapay zekaya gönderilecek veri bulunamadı.");

            string mesaj = VeriyiMetneCevir(gun, oturumlar, urunler) + "\n\nSORU: " + soru.Trim();
            return _servis.YanitAlAsync(SistemTalimati, mesaj);
        }

        private static string VeriyiMetneCevir(DateTime gun, IReadOnlyList<Oturum> oturumlar, IReadOnlyList<Urun> urunler)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"TARİH: {gun.ToString("dd MMMM yyyy dddd", Turkce)}");
            sb.AppendLine();
            sb.AppendLine("OTURUMLAR:");

            foreach (Oturum o in oturumlar)
            {
                string bitis = o.BitisZamani?.ToString("HH:mm") ?? "devam ediyor";
                // Gizlilik: musterinin adi ve telefonu disariya gonderilmez
                string musteri = o.Musteri != null ? "kayıtlı" : "misafir";
                string siparisler = o.Siparisler.Count == 0
                    ? "yok"
                    : string.Join(", ", o.Siparisler.Select(s => $"{s.Adet} {s.Urun.Ad} ({Para(s.Tutar)})"));

                sb.AppendLine(
                    $"- {o.Masa.Ad} ({o.Masa.TurAdi}), müşteri: {musteri}, " +
                    $"{o.BaslangicZamani:HH:mm}-{bitis}, süre: {(int)o.Sure.TotalMinutes} dk, " +
                    $"masa ücreti: {Para(o.GuncelMasaUcreti)}, siparişler: {siparisler}");
            }

            var kapananlar = oturumlar.Where(o => !o.AktifMi).ToList();
            sb.AppendLine();
            sb.AppendLine($"KAPANAN OTURUM GELİRİ: masa {Para(kapananlar.Sum(o => o.MasaUcreti))}, " +
                          $"sipariş {Para(kapananlar.Sum(o => o.Siparisler.Sum(s => s.Tutar)))}, " +
                          $"toplam {Para(kapananlar.Sum(o => o.ToplamUcret))}");
            foreach (OdemeTuru tur in Enum.GetValues<OdemeTuru>())
                sb.AppendLine($"{tur.ToString().ToUpper(Turkce)} ÖDEME: {Para(kapananlar.Where(o => o.Odeme == tur).Sum(o => o.ToplamUcret))}");
            sb.AppendLine($"AÇIK OTURUM SAYISI: {oturumlar.Count - kapananlar.Count}");

            sb.AppendLine();
            sb.AppendLine("GÜNCEL STOK:");
            foreach (Urun u in urunler)
                sb.AppendLine($"- {u.Ad} ({u.Kategori}): {u.StokAdedi} adet, fiyat {Para(u.Fiyat)}");

            return sb.ToString();
        }

        private static string Para(decimal tutar) => tutar.ToString("N2", Turkce) + " TL";
    }
}
