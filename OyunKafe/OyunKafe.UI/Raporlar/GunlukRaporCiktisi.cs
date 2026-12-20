using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using OyunKafe.UI.Modeller;

namespace OyunKafe.UI.Raporlar
{
    // Gunluk raporun yatay A4 ciktisi
    public class GunlukRaporCiktisi : TemelRapor
    {
        // Alan adi, baslik, sutun orani, bicim (bossa metin), saga yasli mi
        private static readonly (string Alan, string Baslik, float Oran, string Bicim, bool Sagda)[] Sutunlar =
        {
            (nameof(OturumSatiri.Masa), "Masa", 1f, "", false),
            (nameof(OturumSatiri.Tur), "Tür", 1.3f, "", false),
            (nameof(OturumSatiri.Musteri), "Müşteri", 2f, "", false),
            (nameof(OturumSatiri.Baslangic), "Başlangıç", 1.1f, "{0:HH:mm}", false),
            (nameof(OturumSatiri.Bitis), "Bitiş", 1f, "{0:HH:mm}", false),
            (nameof(OturumSatiri.Sure), "Süre", 1.2f, "", false),
            (nameof(OturumSatiri.MasaUcreti), "Masa Ücreti", 1.4f, "{0:c2}", true),
            (nameof(OturumSatiri.SiparisTutari), "Sipariş", 1.3f, "{0:c2}", true),
            (nameof(OturumSatiri.Toplam), "Toplam", 1.4f, "{0:c2}", true),
            (nameof(OturumSatiri.Odeme), "Ödeme", 1f, "", false),
            (nameof(OturumSatiri.Durum), "Durum", 1.5f, "", false)
        };

        public GunlukRaporCiktisi(DateTime gun, List<OturumSatiri> satirlar, string ozet) : base(1169, 827, 60)
        {
            DisplayName = $"GunlukRapor_{gun:yyyy-MM-dd}";
            DataSource = satirlar;
            float[] oranlar = Sutunlar.Select(s => s.Oran).ToArray();

            var baslik = new ReportHeaderBand { HeightF = 110 };
            baslik.Controls.Add(Yazi("Oyun Kafe - Günlük Rapor", 0, 32, 16F, true));
            baslik.Controls.Add(Yazi($"{gun:dd MMMM yyyy dddd}", 32, 20));
            baslik.Controls.Add(Yazi(ozet, 58, 40));

            var sutunBasliklari = new PageHeaderBand { HeightF = 28 };
            XRTable basliklar = Satir(0, 26, oranlar,
                Sutunlar.Select(s => Hucre(s.Baslik, kalin: true, s.Sagda)).ToArray());
            basliklar.BackColor = Color.FromArgb(230, 230, 236);
            sutunBasliklari.Controls.Add(basliklar);

            var satir = new DetailBand { HeightF = 24 };
            XRTable veriler = Satir(0, 24, oranlar, Sutunlar.Select(VeriHucresi).ToArray());
            veriler.Borders = BorderSide.Bottom;
            veriler.BorderColor = Color.LightGray;
            satir.Controls.Add(veriler);

            var altBilgi = new PageFooterBand { HeightF = 24 };
            altBilgi.Controls.Add(new XRPageInfo
            {
                BoundsF = new RectangleF(0, 4, IcGenislik, 20),
                TextFormatString = "Sayfa {0} / {1}",
                TextAlignment = TextAlignment.MiddleRight
            });

            Bands.AddRange(new Band[] { baslik, sutunBasliklari, satir, altBilgi });
        }

        private static XRTableCell VeriHucresi((string Alan, string Baslik, float Oran, string Bicim, bool Sagda) sutun)
        {
            XRTableCell hucre = Hucre(string.Empty, sagda: sutun.Sagda);
            hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{sutun.Alan}]"));
            hucre.TextFormatString = sutun.Bicim;
            return hucre;
        }
    }
}
