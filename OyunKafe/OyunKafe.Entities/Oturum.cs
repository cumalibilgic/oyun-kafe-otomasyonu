namespace OyunKafe.Entities
{
    public class Oturum
    {
        public int Id { get; set; }

        public int MasaId { get; set; }
        public Masa Masa { get; set; } = null!;

        public int? MusteriId { get; set; }
        public Musteri? Musteri { get; set; }

        public DateTime BaslangicZamani { get; set; } = DateTime.Now;
        public DateTime? BitisZamani { get; set; }

        public decimal MasaUcreti { get; set; }

        public List<OturumUrun> Siparisler { get; set; } = new List<OturumUrun>();

        public bool AktifMi => BitisZamani == null;

        public TimeSpan Sure => (BitisZamani ?? DateTime.Now) - BaslangicZamani;

        // Acik oturumda su ana kadar islenen ucret, kapanmis oturumda kesinlesen ucret
        public decimal GuncelMasaUcreti => AktifMi ? Masa.UcretHesapla(Sure) : MasaUcreti;

        public decimal ToplamUcret => MasaUcreti + Siparisler.Sum(s => s.Tutar);
    }
}
