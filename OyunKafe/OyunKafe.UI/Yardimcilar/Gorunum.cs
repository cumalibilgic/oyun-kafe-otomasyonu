using DevExpress.Images;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace OyunKafe.UI.Yardimcilar
{
    // Formlarda tekrar eden gorunum islemleri: sure metni, ikonlar, izgara bicimi
    internal static class Gorunum
    {
        public static string SureMetni(TimeSpan sure)
        {
            return $"{(int)sure.TotalHours} sa {sure.Minutes:00} dk";
        }

        // DevExpress'in hazir SVG ikon kutuphanesinden ikon getirir
        public static SvgImage? Ikon(string yol)
        {
            try
            {
                return ImageResourceCache.Default.GetSvgImage(yol)
                    ?? ImageResourceCache.Default.GetSvgImage(yol.Replace(" ", "%20"));
            }
            catch
            {
                return null; // Ikon bulunamazsa buton ikonsuz gorunur
            }
        }

        // Para ve tarih kolonlarini bicimlendirir, Id kolonunu gizler
        public static void IzgarayiBicimle(GridView view)
        {
            foreach (GridColumn kolon in view.Columns)
            {
                if (kolon.FieldName == "Id")
                {
                    kolon.Visible = false;
                    continue;
                }

                Type tip = Nullable.GetUnderlyingType(kolon.ColumnType) ?? kolon.ColumnType;
                if (tip == typeof(decimal))
                {
                    kolon.DisplayFormat.FormatType = FormatType.Numeric;
                    kolon.DisplayFormat.FormatString = "c2";
                }
                else if (tip == typeof(DateTime))
                {
                    kolon.DisplayFormat.FormatType = FormatType.DateTime;
                    kolon.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
                }
            }
            view.BestFitColumns();
        }

        public static void Basliklar(GridView view, params (string alan, string baslik)[] basliklar)
        {
            foreach (var (alan, baslik) in basliklar)
            {
                GridColumn? kolon = view.Columns[alan];
                if (kolon != null)
                    kolon.Caption = baslik;
            }
        }
    }
}
