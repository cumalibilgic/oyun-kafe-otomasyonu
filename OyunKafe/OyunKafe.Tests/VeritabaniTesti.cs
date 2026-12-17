using OyunKafe.Business;
using OyunKafe.DataAccess;

// Testler ayni SQLite dosyasini kullandigi icin sirayla calistirilir
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace OyunKafe.Tests
{
    // Veritabani kullanan testlerin temel sinifi. Her testten once ornek verili temiz bir
    // veritabani kurar. Dosya test klasorundedir; uygulamanin gercek verisine dokunulmaz.
    public abstract class VeritabaniTesti
    {
        protected VeritabaniTesti()
        {
            using (var context = new OyunKafeContext())
                context.Database.EnsureDeleted();

            VeritabaniServisi.Hazirla();
        }
    }
}
