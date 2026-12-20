using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using OyunKafe.Business;
using OyunKafe.Entities;
using OyunKafe.UI.Modeller;
using OyunKafe.UI.Raporlar;
using OyunKafe.UI.Yardimcilar;

namespace OyunKafe.UI
{
    public partial class AnaForm : RibbonForm
    {
        private const int SecimEtiketi = 3; // karttaki "SECILI" etiketinin eleman sirasi

        private readonly MasaServisi _masaServisi = new MasaServisi();
        private readonly OturumServisi _oturumServisi = new OturumServisi();
        private readonly UrunServisi _urunServisi = new UrunServisi();
        private readonly MusteriServisi _musteriServisi = new MusteriServisi();

        private readonly RezervasyonServisi _rezervasyonServisi = new RezervasyonServisi();

        private List<Rezervasyon> _rezervasyonlar = new List<Rezervasyon>(); // bugun bekleyenler
        private List<Masa> _masalar = new List<Masa>();
        private int? _seciliMasaId;
        private Oturum? _aktifOturum;

        public AnaForm()
        {
            InitializeComponent();
            IkonlariAyarla();
            tileMasalar.SelectionColor = Tema.Vurgu;
            tileMasalar.AppearanceGroupText.ForeColor = Tema.IkincilYazi;
            LookupKolonlariniAyarla();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            TumunuYenile();
            timerYenile.Start();
        }

        private void IkonlariAyarla()
        {
            btnYenile.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/actions_refresh.svg");
            btnMasalar.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/electronics_desktopwindows.svg");
            btnUrunler.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/business objects/bo_product.svg");
            btnMusteriler.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/business objects/bo_customer.svg");
            btnRezervasyonlar.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/business objects/bo_scheduler.svg");
            btnRapor.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/business objects/bo_report.svg");
            btnBaslat.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/actions_addcircled.svg");
            btnSiparisEkle.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/shopping_shoppingcart.svg");
            btnSiparisSil.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/actions_delete.svg");
            btnMasaDegistir.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/actions_arrow3right.svg");
            btnKapat.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/security_stop.svg");
            foreach (var buton in new[] { btnBaslat, btnSiparisEkle, btnSiparisSil, btnMasaDegistir, btnKapat })
                buton.ImageOptions.SvgImageSize = new Size(16, 16);
        }

        private void LookupKolonlariniAyarla()
        {
            lookMusteri.Properties.DisplayMember = nameof(Musteri.AdSoyad);
            lookMusteri.Properties.ValueMember = nameof(Musteri.Id);
            lookMusteri.Properties.Columns.Add(new LookUpColumnInfo(nameof(Musteri.AdSoyad), "Ad Soyad"));
            lookMusteri.Properties.Columns.Add(new LookUpColumnInfo(nameof(Musteri.Telefon), "Telefon"));
            lookMusteri.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.True;

            lookUrun.Properties.DisplayMember = nameof(Urun.Ad);
            lookUrun.Properties.ValueMember = nameof(Urun.Id);
            lookUrun.Properties.Columns.Add(new LookUpColumnInfo(nameof(Urun.Ad), "Ürün"));
            lookUrun.Properties.Columns.Add(new LookUpColumnInfo(nameof(Urun.Kategori), "Kategori"));
            lookUrun.Properties.Columns.Add(new LookUpColumnInfo(nameof(Urun.Fiyat), "Fiyat") { FormatType = DevExpress.Utils.FormatType.Numeric, FormatString = "c2" });
            lookUrun.Properties.Columns.Add(new LookUpColumnInfo(nameof(Urun.StokAdedi), "Stok"));
            lookUrun.Properties.PopupWidth = 320;
        }

        // ---------------------------------------------------------------
        // Veri yukleme
        // ---------------------------------------------------------------

        private void TumunuYenile()
        {
            Islem.Calistir(this, () =>
            {
                lookMusteri.Properties.DataSource = _musteriServisi.TumunuGetir();
                lookUrun.Properties.DataSource = _urunServisi.TumunuGetir();
                MasalariYukle();
                DetayiGoster();
            });
        }

        // Masa kartlarini (tile) veritabanindaki guncel durumla yeniden olusturur
        private void MasalariYukle()
        {
            _masalar = _masaServisi.TumunuGetir();
            _rezervasyonlar = _rezervasyonServisi.BugunBekleyenler();
            var aktifOturumlar = _oturumServisi.AktifOturumlar().ToDictionary(o => o.MasaId);

            var grupPc = new TileGroup { Text = "PC MASALARI" };
            var grupPs = new TileGroup { Text = "PLAYSTATION MASALARI" };
            TileItem? seciliKart = null;

            tileMasalar.BeginUpdate();
            tileMasalar.Groups.Clear();
            foreach (Masa masa in _masalar)
            {
                aktifOturumlar.TryGetValue(masa.Id, out Oturum? oturum);
                TileItem kart = KartOlustur(masa, oturum, SiradakiRezervasyon(masa.Id));

                if (masa is PlayStationMasa)
                    grupPs.Items.Add(kart);
                else
                    grupPc.Items.Add(kart);

                if (masa.Id == _seciliMasaId)
                    seciliKart = kart;
            }
            if (grupPc.Items.Count > 0) tileMasalar.Groups.Add(grupPc);
            if (grupPs.Items.Count > 0) tileMasalar.Groups.Add(grupPs);
            tileMasalar.EndUpdate();

            if (seciliKart != null)
                tileMasalar.SelectedItem = seciliKart;
            else
                _seciliMasaId = null; // secili masa silinmis olabilir
            SecimiIsaretle();

            barDurum.Caption = $"Toplam {_masalar.Count} masa  •  Dolu: {aktifOturumlar.Count}  •  Boş: {_masalar.Count - aktifOturumlar.Count}";
            barSaat.Caption = DateTime.Now.ToString("dd MMMM yyyy  HH:mm");
        }

        // Secili kartin sag ustunde "SECILI" etiketi gosterir
        private void SecimiIsaretle()
        {
            foreach (TileGroup grup in tileMasalar.Groups)
                foreach (TileItem kart in grup.Items)
                    kart.Elements[SecimEtiketi].Text = (int)kart.Tag == _seciliMasaId ? "  SEÇİLİ  " : string.Empty;
        }

        private Rezervasyon? SiradakiRezervasyon(int masaId)
        {
            return _rezervasyonlar.FirstOrDefault(r => r.MasaId == masaId);
        }

        private static TileItem KartOlustur(Masa masa, Oturum? oturum, Rezervasyon? rezervasyon)
        {
            bool rezerve = rezervasyon != null && rezervasyon.MasayiTutuyorMu(DateTime.Now);
            Color renk = oturum != null ? Tema.DoluKart : rezerve ? Tema.RezerveKart : Tema.BosKart;

            var kart = new TileItem
            {
                Tag = masa.Id,
                ItemSize = TileItemSize.Wide
            };
            kart.AppearanceItem.Normal.BackColor = renk;
            kart.AppearanceItem.Normal.BorderColor = renk;
            kart.AppearanceItem.Normal.ForeColor = Tema.KartYazi;

            var baslik = new TileItemElement
            {
                Text = masa.Ad,
                TextAlignment = TileItemContentAlignment.TopLeft
            };
            baslik.Appearance.Normal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            kart.Elements.Add(baslik);

            kart.Elements.Add(new TileItemElement
            {
                Text = $"{masa.TurAdi}  •  {masa.SaatlikUcret:c0}/saat\n{masa.Ozellik}",
                TextAlignment = TileItemContentAlignment.MiddleLeft
            });

            string durum = "BOŞ";
            if (rezervasyon != null)
                durum = rezerve
                    ? $"REZERVE  •  {rezervasyon.Baslangic:HH:mm}"
                    : $"BOŞ  •  {rezervasyon.Baslangic:HH:mm} rezervasyonlu";
            if (oturum != null)
            {
                // COK BICIMLILIK: Masa turune gore dogru ucret hesabi calisir
                decimal ucret = oturum.GuncelMasaUcreti + oturum.Siparisler.Sum(s => s.Tutar);
                durum = $"DOLU  •  {Gorunum.SureMetni(oturum.Sure)}  •  {ucret:c2}";
            }

            var durumElemani = new TileItemElement
            {
                Text = durum,
                TextAlignment = TileItemContentAlignment.BottomLeft
            };
            durumElemani.Appearance.Normal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            kart.Elements.Add(durumElemani);

            var secimElemani = new TileItemElement { TextAlignment = TileItemContentAlignment.TopRight };
            secimElemani.Appearance.Normal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            secimElemani.Appearance.Normal.BackColor = Tema.Vurgu;
            kart.Elements.Add(secimElemani);

            return kart;
        }

        // Sagdaki panelde secili masanin oturum bilgisini gosterir
        private void DetayiGoster()
        {
            Masa? masa = _masalar.FirstOrDefault(m => m.Id == _seciliMasaId);
            _aktifOturum = masa == null ? null : _oturumServisi.AktifOturumGetir(masa.Id);
            bool dolu = _aktifOturum != null;

            lookMusteri.Enabled = masa != null && !dolu;
            btnBaslat.Enabled = masa != null && !dolu;
            lookUrun.Enabled = dolu;
            spinAdet.Enabled = dolu;
            btnSiparisEkle.Enabled = dolu;
            btnSiparisSil.Enabled = dolu;
            btnMasaDegistir.Enabled = dolu;
            btnKapat.Enabled = dolu;

            if (masa == null)
            {
                lblMasaBaslik.Text = "Masa seçin";
                lblMasaBilgi.Text = "Soldaki kartlardan bir masaya tıklayın.";
                lookMusteri.EditValue = null;
            }
            else
            {
                lblMasaBaslik.Text = $"{masa.Ad}  ({(dolu ? "Dolu" : "Boş")})";
                lblMasaBilgi.Text = $"{masa.TurAdi}  •  {masa.SaatlikUcret:c2}/saat  •  {masa.Ozellik}";
                lookMusteri.EditValue = _aktifOturum?.MusteriId;

                // Rezerve masada rezervasyon sahibi hazir secili gelir
                Rezervasyon? rezervasyon = SiradakiRezervasyon(masa.Id);
                if (!dolu && rezervasyon != null && rezervasyon.MasayiTutuyorMu(DateTime.Now))
                    lookMusteri.EditValue = rezervasyon.MusteriId;
            }

            if (_aktifOturum == null)
            {
                lblBaslangic.Text = "-";
                lblSure.Text = "-";
                lblMasaUcreti.Text = "-";
                lblToplam.Text = "Toplam: -";
                gridSiparis.DataSource = new List<SiparisSatiri>();
                return;
            }

            lblBaslangic.Text = _aktifOturum.BaslangicZamani.ToString("dd.MM.yyyy HH:mm");
            gridSiparis.DataSource = _aktifOturum.Siparisler.Select(s => new SiparisSatiri(s)).ToList();
            UcretleriGuncelle();
        }

        // Gecen sure ve anlik ucret (zamanlayici ile periyodik guncellenir)
        private void UcretleriGuncelle()
        {
            if (_aktifOturum == null)
                return;

            TimeSpan sure = _aktifOturum.Sure;
            decimal masaUcreti = _aktifOturum.GuncelMasaUcreti;
            decimal siparisToplami = _aktifOturum.Siparisler.Sum(s => s.Tutar);

            lblSure.Text = Gorunum.SureMetni(sure);
            lblMasaUcreti.Text = $"{masaUcreti:c2}";
            lblToplam.Text = $"Toplam: {masaUcreti + siparisToplami:c2}";
        }

        // ---------------------------------------------------------------
        // Olaylar
        // ---------------------------------------------------------------

        private void tileMasalar_ItemClick(object sender, TileItemEventArgs e)
        {
            _seciliMasaId = (int)e.Item.Tag;
            SecimiIsaretle();
            Islem.Calistir(this, DetayiGoster);
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            if (_seciliMasaId is not int masaId)
                return;

            int? musteriId = lookMusteri.EditValue is int id ? id : null;
            if (Islem.Calistir(this, () => _oturumServisi.Baslat(masaId, musteriId)))
                TumunuYenile();
        }

        private void btnSiparisEkle_Click(object sender, EventArgs e)
        {
            if (_aktifOturum == null)
                return;

            int oturumId = _aktifOturum.Id;
            bool basarili = Islem.Calistir(this, () =>
            {
                if (lookUrun.EditValue is not int urunId)
                    throw new IsKuraliException("Lütfen listeden bir ürün seçin.");

                _oturumServisi.SiparisEkle(oturumId, urunId, (int)spinAdet.Value);
            });

            if (basarili)
            {
                spinAdet.Value = 1;
                TumunuYenile(); // stok ve kart ucreti degisti
            }
        }

        private void btnSiparisSil_Click(object sender, EventArgs e)
        {
            if (gridViewSiparis.GetFocusedRow() is not SiparisSatiri siparis)
            {
                Islem.Bilgi(this, "Silmek için listeden bir sipariş seçin.");
                return;
            }

            if (!Islem.Onayla(this, $"{siparis.Adet} x {siparis.UrunAdi} siparişi silinsin mi?\nÜrün stoğa geri eklenecek."))
                return;

            if (Islem.Calistir(this, () => _oturumServisi.SiparisSil(siparis.Id)))
                TumunuYenile();
        }

        private void btnMasaDegistir_Click(object sender, EventArgs e)
        {
            if (_aktifOturum == null)
                return;

            List<Masa> bosMasalar = _masalar.Where(m => !m.DoluMu).ToList();
            if (bosMasalar.Count == 0)
            {
                Islem.Bilgi(this, "Oturumun taşınabileceği boş masa yok.");
                return;
            }

            using var form = new MasaSecForm(_aktifOturum.Masa, bosMasalar);
            if (form.ShowDialog(this) != DialogResult.OK || form.SecilenMasa is not Masa hedef)
                return;

            int oturumId = _aktifOturum.Id;
            if (Islem.Calistir(this, () => _oturumServisi.MasaDegistir(oturumId, hedef.Id)))
                _seciliMasaId = hedef.Id; // oturum yeni masasinda secili kalsin
            TumunuYenile();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            if (_aktifOturum == null)
                return;

            DateTime an = DateTime.Now;
            int oturumId = _aktifOturum.Id;
            using var form = new HesapForm(_aktifOturum, an);
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            Oturum? kapanan = null;
            Islem.Calistir(this, () => kapanan = _oturumServisi.Kapat(oturumId, form.Odeme, an));
            TumunuYenile();

            if (kapanan != null && form.FisIsteniyor)
            {
                using var fis = new HesapFisi(kapanan);
                PdfCikti.KaydetVeAc(this, fis);
            }
        }

        private void timerYenile_Tick(object sender, EventArgs e)
        {
            // Hata olursa zamanlayici her 30 saniyede mesaj kutusu acmasin diye sessizce gecilir
            try
            {
                MasalariYukle();
                UcretleriGuncelle();
            }
            catch
            {
            }
        }

        private void btnYenile_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            TumunuYenile();
        }

        private void btnMasalar_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FormAc(new MasalarForm());
        }

        private void btnUrunler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FormAc(new UrunlerForm());
        }

        private void btnMusteriler_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FormAc(new MusterilerForm());
        }

        private void btnRezervasyonlar_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FormAc(new RezervasyonlarForm());
        }

        private void btnRapor_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FormAc(new GunlukRaporForm());
        }

        // Yonetim formlari kapandiktan sonra degisiklikler ana ekrana yansitilir
        private void FormAc(XtraForm form)
        {
            using (form)
            {
                form.ShowDialog(this);
            }
            TumunuYenile();
        }
    }
}
