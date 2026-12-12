using System.Collections;
using OyunKafe.Business;
using OyunKafe.Entities;
using OyunKafe.UI.Yardimcilar;

namespace OyunKafe.UI
{
    // Musteri ekleme / guncelleme / silme ekrani
    public partial class MusterilerForm : KayitFormu
    {
        private readonly MusteriServisi _servis = new MusteriServisi();
        private List<Musteri> _musteriler = new List<Musteri>();

        public MusterilerForm()
        {
            InitializeComponent();
        }

        protected override IList KayitlariGetir()
        {
            _musteriler = _servis.TumunuGetir();
            return _musteriler;
        }

        protected override int KayitId(object kayit) => ((Musteri)kayit).Id;

        protected override string KayitAdi(object kayit) => ((Musteri)kayit).AdSoyad;

        protected override void KolonlariDuzenle()
        {
            Gorunum.Basliklar(gridViewKayitlar,
                (nameof(Musteri.AdSoyad), "Ad Soyad"),
                (nameof(Musteri.Telefon), "Telefon"),
                (nameof(Musteri.KayitTarihi), "Kayıt Tarihi"));
        }

        protected override void KaydiGoster(object kayit)
        {
            var musteri = (Musteri)kayit;
            txtAdSoyad.Text = musteri.AdSoyad;
            txtTelefon.Text = musteri.Telefon;
        }

        protected override void FormuTemizle()
        {
            txtAdSoyad.Text = string.Empty;
            txtTelefon.Text = string.Empty;
            txtAdSoyad.Focus();
        }

        protected override int KaydiKaydet()
        {
            var musteri = new Musteri
            {
                AdSoyad = txtAdSoyad.Text.Trim(),
                Telefon = txtTelefon.Text.Trim()
            };

            if (SeciliId is int id)
            {
                musteri.Id = id;
                musteri.KayitTarihi = _musteriler.First(m => m.Id == id).KayitTarihi;
                _servis.Guncelle(musteri);
            }
            else
            {
                _servis.Ekle(musteri);
            }
            return musteri.Id;
        }

        protected override void KaydiSil(int id) => _servis.Sil(id);
    }
}
