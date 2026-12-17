namespace OyunKafe.Entities
{
    public class Rezervasyon
    {
        public const int EnAzSure = 30;
        public const int EnCokSure = 480;

        // Rezervasyona bu kadar dakika kala masa baska musteriye verilmez
        public const int TutmaDakikasi = 30;

        public int Id { get; set; }

        public int MasaId { get; set; }
        public Masa Masa { get; set; } = null!;

        public int MusteriId { get; set; }
        public Musteri Musteri { get; set; } = null!;

        // Baslangic ve bitis yalnizca ZamanBelirle ile birlikte degisir (KAPSULLEME)
        public DateTime Baslangic { get; private set; }
        public DateTime Bitis { get; private set; }

        // Musteri gelip oturumu acildiginda true olur
        public bool Geldi { get; set; }

        public int SureDakika => (int)(Bitis - Baslangic).TotalMinutes;

        public void ZamanBelirle(DateTime baslangic, int sureDakika)
        {
            if (sureDakika < EnAzSure || sureDakika > EnCokSure)
                throw new ArgumentException($"Rezervasyon süresi {EnAzSure}-{EnCokSure} dakika arasında olmalıdır.");

            Baslangic = baslangic;
            Bitis = baslangic.AddMinutes(sureDakika);
        }

        public bool MasayiTutuyorMu(DateTime an)
        {
            return !Geldi && an >= Baslangic.AddMinutes(-TutmaDakikasi) && an < Bitis;
        }
    }
}
