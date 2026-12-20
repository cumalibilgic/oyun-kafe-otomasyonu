using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using OyunKafe.Business;
using OyunKafe.Business.YapayZeka;
using OyunKafe.Entities;
using OyunKafe.UI.Modeller;
using OyunKafe.UI.Raporlar;
using OyunKafe.UI.Yardimcilar;

namespace OyunKafe.UI
{
    // Secilen gune ait oturumlar, gelir ozeti, masa bazli gelir grafigi ve Excel cikti
    public partial class GunlukRaporForm : XtraForm
    {
        private readonly OturumServisi _oturumServisi = new OturumServisi();
        private readonly UrunServisi _urunServisi = new UrunServisi();

        // Asistan sadece IYapayZekaServisi arayuzunu bilir; baska bir yapay zeka servisine
        // gecmek icin burada farkli bir sinif vermek yeterli
        private readonly RaporAsistani _asistan = new RaporAsistani(new GeminiServisi());

        private List<Oturum> _oturumlar = new List<Oturum>();
        private DateTime _raporGunu; // ekrandaki verilerin ait oldugu gun

        public GunlukRaporForm()
        {
            InitializeComponent();
            btnGetir.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/actions_refresh.svg");
            btnExcel.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/export/exporttoxlsx.svg");
            btnGetir.ImageOptions.SvgImageSize = new Size(16, 16);
            btnExcel.ImageOptions.SvgImageSize = new Size(16, 16);
            btnPdf.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/export/exporttopdf.svg");
            btnPdf.ImageOptions.SvgImageSize = new Size(16, 16);
            chartGelir.Titles.Add(new ChartTitle { Text = "Masa Bazında Gelir (kapanan oturumlar)" });

            btnOzetle.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/business_piechart.svg");
            btnOzetle.ImageOptions.SvgImageSize = new Size(20, 20);
            lblAsistanBilgi.Appearance.ForeColor = Tema.IkincilYazi;
            grpAsistan.Text = $"Yapay Zeka Asistanı ({_asistan.ServisAdi})";
            if (!_asistan.HazirMi)
                lblAsistanBilgi.Text = "API anahtarı tanımlı değil (README'ye bakın).";
        }

        private void GunlukRaporForm_Load(object sender, EventArgs e)
        {
            dateGun.DateTime = DateTime.Today;
            RaporuGetir();
        }

        private void btnGetir_Click(object sender, EventArgs e)
        {
            RaporuGetir();
        }

        private void RaporuGetir()
        {
            Islem.Calistir(this, () =>
            {
                var oturumlar = _oturumServisi.GunlukOturumlar(dateGun.DateTime);
                _oturumlar = oturumlar;
                _raporGunu = dateGun.DateTime.Date;
                memoYanit.Text = string.Empty;
                var satirlar = oturumlar.Select(o => new OturumSatiri(o)).ToList();

                gridRapor.DataSource = satirlar;
                Gorunum.IzgarayiBicimle(gridViewRapor);
                SaatleriBicimle();
                ToplamlariEkle();
                gridViewRapor.BestFitColumns();

                // Gelir yalnizca kapanmis oturumlardan hesaplanir
                var kapananlar = oturumlar.Where(o => !o.AktifMi).ToList();
                decimal masaGeliri = kapananlar.Sum(o => o.MasaUcreti);
                decimal siparisGeliri = kapananlar.Sum(o => o.Siparisler.Sum(s => s.Tutar));
                int acik = oturumlar.Count - kapananlar.Count;

                lblOzet.Text = $"Oturum: {oturumlar.Count} ({acik} açık)      Kapanan oturum geliri →  Masa: {masaGeliri:c2}   •   " +
                               $"Sipariş: {siparisGeliri:c2}   •   TOPLAM: {masaGeliri + siparisGeliri:c2}\n" +
                               $"Ödeme dağılımı →  {OdemeDagilimi(kapananlar)}";

                GrafigiCiz(kapananlar
                    .GroupBy(o => o.Masa.Ad)
                    .OrderBy(g => g.Key)
                    .Select(g => (g.Key, g.Sum(o => o.ToplamUcret))));
            });
        }

        // Rapor tek gune ait oldugu icin tarih tekrar edilmez, yalnizca saat gosterilir
        private void SaatleriBicimle()
        {
            foreach (string alan in new[] { nameof(OturumSatiri.Baslangic), nameof(OturumSatiri.Bitis) })
                gridViewRapor.Columns[alan].DisplayFormat.FormatString = "HH:mm";
        }

        private static string OdemeDagilimi(List<Oturum> kapananlar)
        {
            var parcalar = Enum.GetValues<OdemeTuru>()
                .Select(tur => $"{tur}: {kapananlar.Where(o => o.Odeme == tur).Sum(o => o.ToplamUcret):c2}")
                .ToList();

            // Odeme turu eklenmeden once kapanan oturumlar
            decimal belirsiz = kapananlar.Where(o => o.Odeme == null).Sum(o => o.ToplamUcret);
            if (belirsiz > 0)
                parcalar.Add($"Belirtilmemiş: {belirsiz:c2}");

            return string.Join("   •   ", parcalar);
        }

        private void ToplamlariEkle()
        {
            foreach (GridColumn kolon in gridViewRapor.Columns)
            {
                kolon.Summary.Clear();
                if (kolon.ColumnType == typeof(decimal))
                    kolon.Summary.Add(SummaryItemType.Sum, kolon.FieldName, "{0:c2}");
            }

            GridColumn? masaKolonu = gridViewRapor.Columns[nameof(OturumSatiri.Masa)];
            masaKolonu?.Summary.Add(SummaryItemType.Count, masaKolonu.FieldName, "{0} oturum");
        }

        private void GrafigiCiz(IEnumerable<(string masa, decimal gelir)> veriler)
        {
            chartGelir.Series.Clear();

            var seri = new Series("Gelir", ViewType.Bar);
            foreach (var (masa, gelir) in veriler)
                seri.Points.Add(new SeriesPoint(masa, gelir));

            seri.LabelsVisibility = DefaultBoolean.True;
            seri.View.Color = Tema.Vurgu;
            seri.Label.TextPattern = "{V:c0}";
            chartGelir.Series.Add(seri);
        }

        private async void btnOzetle_Click(object sender, EventArgs e)
        {
            await YapayZekayaSor(RaporAsistani.VarsayilanSoru);
        }

        private async void btnSor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(memoSoru.Text))
            {
                Islem.Bilgi(this, "Lütfen önce bir soru yazın.");
                memoSoru.Focus();
                return;
            }
            await YapayZekayaSor(memoSoru.Text);
        }

        private async Task YapayZekayaSor(string soru)
        {
            AsistanMesgul(true);
            memoYanit.Text = "Yapay zeka düşünüyor...";

            string yanit = string.Empty;
            bool basarili = await Islem.CalistirAsync(this, async () =>
            {
                List<Urun> urunler = _urunServisi.TumunuGetir();
                yanit = await _asistan.SorAsync(_raporGunu, _oturumlar, urunler, soru);
            });

            // Yanit beklenirken pencere kapatilmis olabilir
            if (IsDisposed)
                return;

            // MemoEdit satir sonu olarak \r\n bekler
            memoYanit.Text = basarili ? yanit.ReplaceLineEndings("\r\n") : string.Empty;
            AsistanMesgul(false);
        }

        private void AsistanMesgul(bool mesgul)
        {
            btnOzetle.Enabled = !mesgul;
            btnSor.Enabled = !mesgul;
            btnGetir.Enabled = !mesgul;
            UseWaitCursor = mesgul;
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            if (gridViewRapor.DataRowCount == 0)
            {
                Islem.Bilgi(this, "Aktarılacak kayıt yok.");
                return;
            }

            using var dialog = new XtraSaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = $"GunlukRapor_{dateGun.DateTime:yyyy-MM-dd}.xlsx"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            if (Islem.Calistir(this, () => gridViewRapor.ExportToXlsx(dialog.FileName)))
                Islem.Bilgi(this, "Rapor kaydedildi:\n" + dialog.FileName);
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            if (_oturumlar.Count == 0)
            {
                Islem.Bilgi(this, "Aktarılacak kayıt yok.");
                return;
            }

            var satirlar = _oturumlar.Select(o => new OturumSatiri(o)).ToList();
            using var rapor = new GunlukRaporCiktisi(_raporGunu, satirlar, lblOzet.Text);
            PdfCikti.KaydetVeAc(this, rapor);
        }
    }
}
