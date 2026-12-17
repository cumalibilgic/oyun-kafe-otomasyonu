using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using OyunKafe.DataAccess;

namespace OyunKafe.Business
{
    public static class VeritabaniServisi
    {
        // Veritabani yoksa ornek verilerle olusturur, varsa eksik migration'lari uygular
        public static void Hazirla()
        {
            using var context = new OyunKafeContext();
            EskiVeritabaniniTani(context);
            context.Database.Migrate();
        }

        // Migration'a gecilmeden once olusan veritabanlarinda tablolar vardir ama migration gecmisi yoktur.
        // Ilk migration uygulanmis sayilir; boylece tablolar yeniden olusturulmaz ve kayitlar korunur.
        private static void EskiVeritabaniniTani(OyunKafeContext context)
        {
            var gecmis = context.GetService<IHistoryRepository>();
            if (!TabloVarMi(context, "Masalar") || gecmis.Exists())
                return;

            string ilkMigration = context.Database.GetMigrations().First();
            context.Database.ExecuteSqlRaw(gecmis.GetCreateScript());
            context.Database.ExecuteSqlRaw(
                gecmis.GetInsertScript(new HistoryRow(ilkMigration, ProductInfo.GetVersion())));
        }

        private static bool TabloVarMi(OyunKafeContext context, string tablo)
        {
            return context.Database
                .SqlQuery<int>($"SELECT COUNT(*) AS Value FROM sqlite_master WHERE type = 'table' AND name = {tablo}")
                .Single() > 0;
        }
    }
}
