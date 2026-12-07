using OyunKafe.DataAccess;

namespace OyunKafe.Business
{
    public static class VeritabaniServisi
    {
        // Veritabani dosyasi yoksa tablolari ve ornek verileri olusturur
        public static void Hazirla()
        {
            using var context = new OyunKafeContext();
            context.Database.EnsureCreated();
        }
    }
}
