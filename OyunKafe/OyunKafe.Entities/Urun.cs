namespace OyunKafe.Entities
{
    public class Urun
    {
        private decimal _fiyat;
        private int _stokAdedi;

        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string Kategori { get; set; } = string.Empty;

        public decimal Fiyat
        {
            get { return _fiyat; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Fiyat 0'dan büyük olmalıdır.");
                _fiyat = value;
            }
        }

        public int StokAdedi
        {
            get { return _stokAdedi; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Stok adedi negatif olamaz.");
                _stokAdedi = value;
            }
        }
    }
}
