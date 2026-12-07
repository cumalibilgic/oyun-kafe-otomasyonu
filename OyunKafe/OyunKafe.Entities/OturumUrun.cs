namespace OyunKafe.Entities
{
    public class OturumUrun
    {
        public int Id { get; set; }

        public int OturumId { get; set; }
        public Oturum Oturum { get; set; } = null!;

        public int UrunId { get; set; }
        public Urun Urun { get; set; } = null!;

        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }

        public decimal Tutar => Adet * BirimFiyat;
    }
}
