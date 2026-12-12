namespace OyunKafe.Entities
{
    public class PlayStationMasa : Masa
    {
        private int _kolSayisi = 2;

        public string KonsolModeli { get; set; } = "PS5";

        public decimal EkKolUcreti { get; set; } = 20;

        public int KolSayisi
        {
            get { return _kolSayisi; }
            set
            {
                if (value < 1 || value > 4)
                    throw new ArgumentException("Kol sayısı 1 ile 4 arasında olmalıdır.");

                _kolSayisi = value;
            }
        }

        public override string TurAdi => "PlayStation";

        public override string Ozellik => $"{KonsolModeli} • {KolSayisi} kol";

        public override decimal UcretHesapla(TimeSpan sure)
        {
            decimal temelUcret = base.UcretHesapla(sure);

            int ekKol = Math.Max(0, KolSayisi - 2);
            decimal saat = (decimal)sure.TotalHours;
            decimal ekUcret = Math.Round(ekKol * EkKolUcreti * saat, 2);

            return temelUcret + ekUcret;
        }
    }
}