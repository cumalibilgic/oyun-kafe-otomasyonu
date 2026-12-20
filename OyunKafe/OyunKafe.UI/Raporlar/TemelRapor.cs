using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace OyunKafe.UI.Raporlar
{
    // PDF ciktilarinin ortak temel sinifi (KALITIM): sayfa ve tablo olusturma.
    // Olculer inc'in yuzde biri cinsindendir (100 = 2,54 cm).
    public abstract class TemelRapor : XtraReport
    {
        protected const string YaziTipi = "Segoe UI";

        protected TemelRapor(float genislik, float yukseklik, float kenar)
        {
            PaperKind = DXPaperKind.Custom;
            PageWidthF = genislik;
            PageHeightF = yukseklik;
            Margins = new DXMargins(kenar, kenar, kenar, kenar);
            Font = new DXFont(YaziTipi, 9F);
        }

        protected float IcGenislik => PageWidthF - Margins.Left - Margins.Right;

        protected XRLabel Yazi(string metin, float y, float yukseklik, float punto = 9F,
            bool kalin = false, TextAlignment hiza = TextAlignment.MiddleLeft)
        {
            return new XRLabel
            {
                Text = metin,
                Multiline = true,
                BoundsF = new RectangleF(0, y, IcGenislik, yukseklik),
                Font = new DXFont(YaziTipi, punto, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
                TextAlignment = hiza
            };
        }

        // Tek satirlik tablo; "oranlar" sutun genisliklerinin birbirine oranidir
        protected XRTable Satir(float y, float yukseklik, float[] oranlar, params XRTableCell[] hucreler)
        {
            var tablo = new XRTable { BoundsF = new RectangleF(0, y, IcGenislik, yukseklik) };
            var satir = new XRTableRow();

            tablo.BeginInit();
            for (int i = 0; i < hucreler.Length; i++)
            {
                hucreler[i].Weight = oranlar[i];
                satir.Cells.Add(hucreler[i]);
            }
            tablo.Rows.Add(satir);
            tablo.EndInit();
            return tablo;
        }

        protected static XRTableCell Hucre(string metin, bool kalin = false, bool sagda = false)
        {
            var hucre = new XRTableCell
            {
                Padding = new PaddingInfo(6, 6, 0, 0), // yan yana sutunlar bitismesin
                Text = metin,
                TextAlignment = sagda ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft
            };
            if (kalin)
                hucre.Font = new DXFont(YaziTipi, 9F, DXFontStyle.Bold);
            return hucre;
        }

        protected XRLine Cizgi(float y)
        {
            return new XRLine { BoundsF = new RectangleF(0, y, IcGenislik, 8), ForeColor = Color.Gray };
        }
    }
}
