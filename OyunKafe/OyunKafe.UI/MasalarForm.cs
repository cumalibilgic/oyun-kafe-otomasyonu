using System.Collections;
using OyunKafe.Business;
using OyunKafe.Entities;
using OyunKafe.UI.Modeller;

namespace OyunKafe.UI
{
    // Masa ekleme / guncelleme / silme ekrani. Ortak akis KayitFormu'ndan gelir.
    public partial class MasalarForm : KayitFormu
    {
        private readonly MasaServisi _servis = new MasaServisi();
        private List<Masa> _masalar = new List<Masa>();

        public MasalarForm()
        {
            InitializeComponent();
            TurAlanlariniAyarla();
        }

        private bool PlayStationSecili => (radioTur.EditValue as string) == "PlayStation";

        protected override IList KayitlariGetir()
        {
            _masalar = _servis.TumunuGetir();
            return _masalar.Select(m => new MasaSatiri(m)).ToList();
        }

        protected override int KayitId(object kayit) => ((MasaSatiri)kayit).Id;

        protected override string KayitAdi(object kayit) => ((MasaSatiri)kayit).Ad;

        protected override void KaydiGoster(object kayit)
        {
            Masa masa = _masalar.First(m => m.Id == KayitId(kayit));

            txtAd.Text = masa.Ad;
            spinUcret.Value = masa.SaatlikUcret;
            radioTur.EditValue = masa.TurAdi;
            radioTur.Enabled = false; // kayitli masanin turu degistirilemez

            // Masanin gercek turune gore ilgili alanlar doldurulur
            switch (masa)
            {
                case PcMasa pc:
                    txtEkranKarti.Text = pc.EkranKarti;
                    break;
                case PlayStationMasa ps:
                    cmbKonsol.Text = ps.KonsolModeli;
                    spinKol.Value = ps.KolSayisi;
                    spinEkKol.Value = ps.EkKolUcreti;
                    break;
            }
            TurAlanlariniAyarla();
        }

        protected override void FormuTemizle()
        {
            txtAd.Text = string.Empty;
            spinUcret.Value = 40;
            radioTur.Enabled = true;
            radioTur.EditValue = "PC";
            txtEkranKarti.Text = string.Empty;
            cmbKonsol.Text = "PS5";
            spinKol.Value = 2;
            spinEkKol.Value = 20;
            TurAlanlariniAyarla();
            txtAd.Focus();
        }

        protected override int KaydiKaydet()
        {
            // Secilen ture gore dogru alt sinif nesnesi olusturulur
            Masa masa = PlayStationSecili
                ? new PlayStationMasa
                {
                    KonsolModeli = cmbKonsol.Text.Trim(),
                    KolSayisi = (int)spinKol.Value,
                    EkKolUcreti = spinEkKol.Value
                }
                : new PcMasa
                {
                    EkranKarti = txtEkranKarti.Text.Trim()
                };

            masa.Ad = txtAd.Text.Trim();
            masa.SaatlikUcret = spinUcret.Value; // 0 ise entity ArgumentException firlatir

            if (SeciliId is int id)
            {
                masa.Id = id;
                masa.DoluMu = _masalar.First(m => m.Id == id).DoluMu;
                _servis.Guncelle(masa);
            }
            else
            {
                _servis.Ekle(masa);
            }
            return masa.Id;
        }

        protected override void KaydiSil(int id) => _servis.Sil(id);

        private void radioTur_EditValueChanged(object sender, EventArgs e)
        {
            TurAlanlariniAyarla();
        }

        // PC secildiginde ekran karti, PlayStation secildiginde konsol alanlari gorunur
        private void TurAlanlariniAyarla()
        {
            bool ps = PlayStationSecili;
            lblEkranKarti.Visible = txtEkranKarti.Visible = !ps;
            lblKonsol.Visible = cmbKonsol.Visible = ps;
            lblKol.Visible = spinKol.Visible = ps;
            lblEkKol.Visible = spinEkKol.Visible = ps;
        }
    }
}
