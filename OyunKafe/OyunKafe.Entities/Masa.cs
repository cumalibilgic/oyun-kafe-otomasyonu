namespace OyunKafe.Entities
{
    public abstract class Masa
    {
        private decimal _saatlikUcret;

        public int Id { get; set; }

        public string Ad { get; set; } = string.Empty;

        public bool DoluMu { get; set; }

        public decimal SaatlikUcret
        {
            get { return _saatlikUcret; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Saatlik ücret 0'dan büyük olmalıdır.");

                _saatlikUcret = value;
            }
        }

        public abstract string TurAdi { get; }

        // Her masa turu kendi ozelliklerini farkli sekilde ozetler (cok bicimlilik)
        public abstract string Ozellik { get; }

        public virtual decimal UcretHesapla(TimeSpan sure)
        {
            decimal saat = (decimal)sure.TotalHours;
            return Math.Round(saat * SaatlikUcret, 2);
        }
    }
}