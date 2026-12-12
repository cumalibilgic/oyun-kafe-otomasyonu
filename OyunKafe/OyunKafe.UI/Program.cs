using System.Globalization;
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
            Yardimcilar.Tema.Uygula();

            // Para birimi (₺) ve tarih bicimleri Turkce gosterilsin
            var turkce = new CultureInfo("tr-TR");
            CultureInfo.DefaultThreadCurrentCulture = turkce;
            CultureInfo.DefaultThreadCurrentUICulture = turkce;
            Thread.CurrentThread.CurrentCulture = turkce;
            Thread.CurrentThread.CurrentUICulture = turkce;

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

            Application.Run(new AnaForm());
        }
    }
}
