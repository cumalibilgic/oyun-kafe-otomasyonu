using System.Collections;
using OyunKafe.Business;
using OyunKafe.Entities;
using OyunKafe.UI.Yardimcilar;

namespace OyunKafe.UI
{
    // Urun ekleme / guncelleme / silme ve stok takibi ekrani
    public partial class UrunlerForm : KayitFormu
    {
        private const int KritikStok = 10;

        private readonly UrunServisi _servis = new UrunServisi();

        public UrunlerForm()
        {
            InitializeComponent();
            gridViewKayitlar.RowCellStyle += gridViewKayitlar_RowCellStyle;
        }

        protected override IList KayitlariGetir() => _servis.TumunuGetir();

        protected override int KayitId(object kayit) => ((Urun)kayit).Id;

        protected override string KayitAdi(object kayit) => ((Urun)kayit).Ad;

        protected override void KolonlariDuzenle()
        {
            Gorunum.Basliklar(gridViewKayitlar,
                (nameof(Urun.Ad), "Ürün"),
                (nameof(Urun.Kategori), "Kategori"),
                (nameof(Urun.Fiyat), "Fiyat"),
                (nameof(Urun.StokAdedi), "Stok"));
        }

        protected override void KaydiGoster(object kayit)
        {
            var urun = (Urun)kayit;
            txtAd.Text = urun.Ad;
            cmbKategori.Text = urun.Kategori;
            spinFiyat.Value = urun.Fiyat;
            spinStok.Value = urun.StokAdedi;
        }

        protected override void FormuTemizle()
        {
            txtAd.Text = string.Empty;
            cmbKategori.Text = string.Empty;
            spinFiyat.Value = 0;
            spinStok.Value = 0;
            txtAd.Focus();
        }

        protected override int KaydiKaydet()
        {
            // Fiyat 0 veya stok negatifse Urun sinifindaki dogrulama hata firlatir (kapsulleme)
            var urun = new Urun
            {
                Ad = txtAd.Text.Trim(),
                Kategori = cmbKategori.Text.Trim(),
                Fiyat = spinFiyat.Value,
                StokAdedi = (int)spinStok.Value
            };

            if (SeciliId is int id)
            {
                urun.Id = id;
                _servis.Guncelle(urun);
            }
            else
            {
                _servis.Ekle(urun);
            }
            return urun.Id;
        }

        protected override void KaydiSil(int id) => _servis.Sil(id);

        // Stogu azalan urunler kirmizi gosterilir
        private void gridViewKayitlar_RowCellStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName != nameof(Urun.StokAdedi))
                return;

            if (gridViewKayitlar.GetRow(e.RowHandle) is Urun urun && urun.StokAdedi <= KritikStok)
            {
                e.Appearance.ForeColor = Color.Firebrick;
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
        }
    }
}
