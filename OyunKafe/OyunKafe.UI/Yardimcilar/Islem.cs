using DevExpress.XtraEditors;
using OyunKafe.Business;

namespace OyunKafe.UI.Yardimcilar
{
    // Arayuzdeki tum islemler bu sinif uzerinden calistirilir.
    // Boylece hata yonetimi (try/catch) tek bir yerde toplanir ve
    // kullaniciya hatanin turune gore anlamli bir mesaj gosterilir.
    internal static class Islem
    {
        public static bool Calistir(IWin32Window sahip, Action islem)
        {
            try
            {
                islem();
                return true;
            }
            catch (Exception ex)
            {
                HatayiGoster(sahip, ex);
                return false;
            }
        }

        // Uzun suren (ornegin internet uzerinden yapay zeka) islemler icin asenkron surum.
        // Islem beklenirken arayuz donmaz; hatalar senkron surumdeki gibi ele alinir.
        public static async Task<bool> CalistirAsync(IWin32Window sahip, Func<Task> islem)
        {
            try
            {
                await islem();
                return true;
            }
            catch (Exception ex)
            {
                // Beklerken pencere kapatildiysa mesaj gosterilecek bir sahip kalmamistir
                if (sahip is Control { IsDisposed: true })
                    return false;

                HatayiGoster(sahip, ex);
                return false;
            }
        }

        private static void HatayiGoster(IWin32Window sahip, Exception ex)
        {
            switch (ex)
            {
                case IsKuraliException:
                    // Is kurali ihlali: dolu masa, yetersiz stok, eksik API anahtari vb.
                    XtraMessageBox.Show(sahip, ex.Message, "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;

                case ArgumentException:
                    // Entity property'lerindeki dogrulamalardan gelir (ornegin fiyat <= 0)
                    XtraMessageBox.Show(sahip, ex.Message, "Geçersiz Değer",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;

                default:
                    XtraMessageBox.Show(sahip,
                        "Beklenmeyen bir hata oluştu:\n" + ex.GetBaseException().Message,
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        public static bool Onayla(IWin32Window sahip, string mesaj)
        {
            return XtraMessageBox.Show(sahip, mesaj, "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void Bilgi(IWin32Window sahip, string mesaj, string baslik = "Bilgi")
        {
            XtraMessageBox.Show(sahip, mesaj, baslik,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
