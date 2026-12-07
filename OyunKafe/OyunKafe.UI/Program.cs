using DevExpress.XtraEditors;
using OyunKafe.Business;

namespace OyunKafe.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            try
            {
                VeritabaniServisi.Hazirla();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Veritabanı hazırlanırken hata oluştu:\n" + ex.Message,
                    "Oyun Kafe", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new Form1());
        }
    }
}
