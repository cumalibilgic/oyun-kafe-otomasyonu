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

        // Acik oturumlarda ve odeme turu eklenmeden once kapananlarda null
        public OdemeTuru? Odeme { get; set; }

        // Masa transferi: onceki masalarda biriken ucret ve simdiki masaya gecis zamani (tasinmadiysa null)
        public decimal DevredenUcret { get; private set; }
        public DateTime? MasayaGecisZamani { get; private set; }

        public List<OturumUrun> Siparisler { get; set; } = new List<OturumUrun>();

        public bool AktifMi => BitisZamani == null;

        public TimeSpan Sure => (BitisZamani ?? DateTime.Now) - BaslangicZamani;

        // Acik oturumda su ana kadar islenen ucret, kapanmis oturumda kesinlesen ucret
        public decimal GuncelMasaUcreti => AktifMi ? MasaUcretiHesapla(DateTime.Now) : MasaUcreti;

        public decimal ToplamUcret => MasaUcreti + Siparisler.Sum(s => s.Tutar);

        // Onceki masalardan devreden ucret + simdiki masada gecen surenin ucreti
        // COK BICIMLILIK: Masa PC ise normal hesap, PlayStation ise ek kollu hesap calisir
        public decimal MasaUcretiHesapla(DateTime an)
        {
            return DevredenUcret + Masa.UcretHesapla(an - (MasayaGecisZamani ?? BaslangicZamani));
        }

        // O ana kadarki ucreti eski masanin tarifesiyle sabitler ve oturumu yeni masaya baglar
        public void MasaDegistir(Masa yeniMasa, DateTime an)
        {
            DevredenUcret = MasaUcretiHesapla(an);
            MasayaGecisZamani = an;
            Masa = yeniMasa;
            MasaId = yeniMasa.Id;
        }
    }
}
