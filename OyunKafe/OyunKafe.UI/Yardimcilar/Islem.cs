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
            catch (IsKuraliException ex)
            {
                // Is kurali ihlali: dolu masa, yetersiz stok vb.
                XtraMessageBox.Show(sahip, ex.Message, "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                // Entity property'lerindeki dogrulamalardan gelir (ornegin fiyat <= 0)
                XtraMessageBox.Show(sahip, ex.Message, "Geçersiz Değer",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(sahip,
                    "Beklenmeyen bir hata oluştu:\n" + ex.GetBaseException().Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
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
