namespace OyunKafe.Business.YapayZeka
{
    // Yapay zeka saglayicisindan bagimsiz arayuz.
    // Uygulama bu arayuzu kullanir; ileride Gemini yerine baska bir servis
    // (yerel Ollama modeli vb.) eklemek icin sadece yeni bir sinif yazmak yeterli olur.
    public interface IYapayZekaServisi
    {
        // Arayuzde gosterilecek saglayici adi
        string Ad { get; }

        // API anahtari gibi gerekli ayarlar yapilmis mi?
        bool HazirMi { get; }

        Task<string> YanitAlAsync(string sistemTalimati, string mesaj);
    }
}
