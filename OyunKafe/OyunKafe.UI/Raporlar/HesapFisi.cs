using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using OyunKafe.Entities;
using OyunKafe.UI.Yardimcilar;

namespace OyunKafe.UI.Raporlar
{
    // Kapanan oturumun A5 boyutunda hesap fisi
    public class HesapFisi : TemelRapor
    {
        private const float SatirYuksekligi = 20;

        private readonly DetailBand _govde = new DetailBand();
        private float _y;

        public HesapFisi(Oturum oturum) : base(583, 827, 60)
        {
            DisplayName = $"Fis_{oturum.Id}";
            Bands.Add(_govde);

            Ekle(Yazi("OYUN KAFE", _y, 32, 16F, true, TextAlignment.MiddleCenter), 32);
            Ekle(Yazi("Hesap Fişi", _y, 20, 9F, false, TextAlignment.MiddleCenter), 20);
            Ekle(Cizgi(_y), 12);

            BilgiEkle("Fiş no:", oturum.Id.ToString());
            BilgiEkle("Masa:", $"{oturum.Masa.Ad} ({oturum.Masa.TurAdi})");
            BilgiEkle("Müşteri:", oturum.Musteri?.AdSoyad ?? "Misafir");
            BilgiEkle("Başlangıç:", $"{oturum.BaslangicZamani:dd.MM.yyyy HH:mm}");
            BilgiEkle("Bitiş:", $"{oturum.BitisZamani:dd.MM.yyyy HH:mm}");
            BilgiEkle("Süre:", Gorunum.SureMetni(oturum.Sure));
            Ekle(Cizgi(_y), 12);

            TutarEkle("Masa ücreti", oturum.MasaUcreti);
            foreach (OturumUrun siparis in oturum.Siparisler)
                TutarEkle($"{siparis.Adet} x {siparis.Urun.Ad}", siparis.Tutar);
            Ekle(Cizgi(_y), 12);

            TutarEkle("TOPLAM", oturum.ToplamUcret, true);
            BilgiEkle("Ödeme türü:", oturum.Odeme?.ToString() ?? "-");
            Ekle(Cizgi(_y), 12);
            Ekle(Yazi("Bizi tercih ettiğiniz için teşekkürler.\nMali değeri yoktur.", _y, 36, 8F, false,
                TextAlignment.MiddleCenter), 36);

            _govde.HeightF = _y;
        }

        private void BilgiEkle(string baslik, string deger)
        {
            Ekle(Satir(_y, SatirYuksekligi, new[] { 1f, 2f }, Hucre(baslik), Hucre(deger, sagda: true)), SatirYuksekligi);
        }

        private void TutarEkle(string aciklama, decimal tutar, bool kalin = false)
        {
            Ekle(Satir(_y, SatirYuksekligi, new[] { 2f, 1f },
                Hucre(aciklama, kalin), Hucre($"{tutar:c2}", kalin, sagda: true)), SatirYuksekligi);
        }

        private void Ekle(XRControl kontrol, float yukseklik)
        {
            _govde.Controls.Add(kontrol);
            _y += yukseklik;
        }
    }
}
