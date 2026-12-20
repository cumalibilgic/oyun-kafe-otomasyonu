using DevExpress.XtraEditors;
using OyunKafe.Entities;
using OyunKafe.UI.Yardimcilar;

namespace OyunKafe.UI
{
    // Oturum kapatilirken hesabi gosterir ve odeme turunu sorar
    public partial class HesapForm : XtraForm
    {
        public HesapForm()
        {
            InitializeComponent();
        }

        // Ekranda gorunen tutar ile tahsil edilen tutar ayni olsun diye ucret "an"a gore hesaplanir
        public HesapForm(Oturum oturum, DateTime an) : this()
        {
            decimal masaUcreti = oturum.MasaUcretiHesapla(an);
            decimal siparisler = oturum.Siparisler.Sum(s => s.Tutar);

            lblMasa.Text = oturum.Masa.Ad;
            lblSure.Text = Gorunum.SureMetni(an - oturum.BaslangicZamani);
            lblMasaUcreti.Text = $"{masaUcreti:c2}";
            lblSiparisler.Text = $"{siparisler:c2}";
            lblToplam.Text = $"Toplam: {masaUcreti + siparisler:c2}";
        }

        public OdemeTuru Odeme => radioOdeme.SelectedIndex == 1 ? OdemeTuru.Kart : OdemeTuru.Nakit;

        public bool FisIsteniyor => chkFis.Checked;
    }
}
