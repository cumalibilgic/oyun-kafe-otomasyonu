using System.Diagnostics;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;

namespace OyunKafe.UI.Yardimcilar
{
    internal static class PdfCikti
    {
        // Kayit yerini sorar, raporu PDF olarak kaydeder ve varsayilan PDF programinda acar
        public static void KaydetVeAc(IWin32Window sahip, XtraReport rapor)
        {
            using var dialog = new XtraSaveFileDialog
            {
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = rapor.DisplayName + ".pdf"
            };

            if (dialog.ShowDialog(sahip) != DialogResult.OK)
                return;

            Islem.Calistir(sahip, () =>
            {
                rapor.ExportToPdf(dialog.FileName);
                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            });
        }
    }
}
