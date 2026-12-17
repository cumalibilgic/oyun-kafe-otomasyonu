using System.Collections;
using DevExpress.XtraEditors.Controls;
using OyunKafe.Business;
using OyunKafe.Entities;
using OyunKafe.UI.Modeller;

namespace OyunKafe.UI
{
    // Rezervasyon ekleme / guncelleme / silme ekrani
    public partial class RezervasyonlarForm : KayitFormu
    {
        private readonly RezervasyonServisi _servis = new RezervasyonServisi();
        private readonly MasaServisi _masaServisi = new MasaServisi();
        private readonly MusteriServisi _musteriServisi = new MusteriServisi();
        private List<Rezervasyon> _rezervasyonlar = new List<Rezervasyon>();

        public RezervasyonlarForm()
        {
            InitializeComponent();

            lookMasa.Properties.DisplayMember = nameof(Masa.Ad);
            lookMasa.Properties.ValueMember = nameof(Masa.Id);
            lookMasa.Properties.Columns.Add(new LookUpColumnInfo(nameof(Masa.Ad), "Masa"));
            lookMasa.Properties.Columns.Add(new LookUpColumnInfo(nameof(Masa.Ozellik), "Özellik"));

            lookMusteri.Properties.DisplayMember = nameof(Musteri.AdSoyad);
            lookMusteri.Properties.ValueMember = nameof(Musteri.Id);
            lookMusteri.Properties.Columns.Add(new LookUpColumnInfo(nameof(Musteri.AdSoyad), "Ad Soyad"));
            lookMusteri.Properties.Columns.Add(new LookUpColumnInfo(nameof(Musteri.Telefon), "Telefon"));
        }

        protected override IList KayitlariGetir()
        {
            lookMasa.Properties.DataSource = _masaServisi.TumunuGetir();
            lookMusteri.Properties.DataSource = _musteriServisi.TumunuGetir();
            _rezervasyonlar = _servis.TumunuGetir();
            return _rezervasyonlar.Select(r => new RezervasyonSatiri(r)).ToList();
        }

        protected override int KayitId(object kayit) => ((RezervasyonSatiri)kayit).Id;

        protected override string KayitAdi(object kayit)
        {
            var satir = (RezervasyonSatiri)kayit;
            return $"{satir.Masa} - {satir.Musteri} ({satir.Baslangic:dd.MM.yyyy HH:mm})";
        }

        protected override void KaydiGoster(object kayit)
        {
            Rezervasyon rezervasyon = _rezervasyonlar.First(r => r.Id == KayitId(kayit));
            lookMasa.EditValue = rezervasyon.MasaId;
            lookMusteri.EditValue = rezervasyon.MusteriId;
            dateTarih.DateTime = rezervasyon.Baslangic.Date;
            timeSaat.Time = rezervasyon.Baslangic;
            spinSure.Value = rezervasyon.SureDakika;
        }

        protected override void FormuTemizle()
        {
            // Varsayilan zaman: bir sonraki tam saat
            DateTime sonrakiSaat = DateTime.Today.AddHours(DateTime.Now.Hour + 1);
            lookMasa.EditValue = null;
            lookMusteri.EditValue = null;
            dateTarih.DateTime = sonrakiSaat.Date;
            timeSaat.Time = sonrakiSaat;
            spinSure.Value = 60;
            lookMasa.Focus();
        }

        protected override int KaydiKaydet()
        {
            if (lookMasa.EditValue is not int masaId)
                throw new IsKuraliException("Lütfen bir masa seçin.");
            if (lookMusteri.EditValue is not int musteriId)
                throw new IsKuraliException("Lütfen bir müşteri seçin.");

            var rezervasyon = new Rezervasyon { MasaId = masaId, MusteriId = musteriId };
            TimeSpan saat = new TimeSpan(timeSaat.Time.Hour, timeSaat.Time.Minute, 0);
            rezervasyon.ZamanBelirle(dateTarih.DateTime.Date + saat, (int)spinSure.Value);

            if (SeciliId is int id)
            {
                rezervasyon.Id = id;
                _servis.Guncelle(rezervasyon);
            }
            else
            {
                _servis.Ekle(rezervasyon);
            }
            return rezervasyon.Id;
        }

        protected override void KaydiSil(int id) => _servis.Sil(id);
    }
}
