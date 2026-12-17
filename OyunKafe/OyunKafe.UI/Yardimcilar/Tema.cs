using DevExpress.LookAndFeel;

namespace OyunKafe.UI.Yardimcilar
{
    // Uygulamanin renk paleti tek yerde tanimlanir; formlar renkleri buradan alir.
    internal static class Tema
    {
        public const string Skin = "WXI";
        public const string Palet = "Darkness";

        // Vurgu rengi (secili kart, grafik cubuklari)
        public static readonly Color Vurgu = Color.FromArgb(124, 92, 255);      // #7C5CFF

        // Masa kartlari
        public static readonly Color BosKart = Color.FromArgb(31, 138, 112);    // #1F8A70 zumrut
        public static readonly Color DoluKart = Color.FromArgb(224, 90, 71);    // #E05A47 mercan
        public static readonly Color RezerveKart = Color.FromArgb(184, 121, 22);  // #B87916 kehribar
        public static readonly Color KartYazi = Color.FromArgb(242, 242, 245);  // #F2F2F5

        // Uyari ve ikincil metinler
        public static readonly Color Uyari = Color.FromArgb(255, 122, 107);     // kritik stok
        public static readonly Color IkincilYazi = Color.FromArgb(160, 163, 178);

        public static void Uygula()
        {
            UserLookAndFeel.Default.SetSkinStyle(Skin, Palet);
        }
    }
}
