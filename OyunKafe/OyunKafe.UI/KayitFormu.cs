using System.Collections;
using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using OyunKafe.UI.Yardimcilar;

namespace OyunKafe.UI
{
    // Masa, urun, musteri ve rezervasyon formlarinin ortak temel sinifi (KALITIM).
    //
    // Listeleme, kayit secme, yeni / kaydet / sil akisi burada bir kez yazilir.
    // Turetilen formlar sadece kendilerine ozgu adimlari override eder
    // (Template Method deseni). Boylece her formda ayni kod tekrar edilmez.
    //
    // Not: Visual Studio tasarimcisi abstract bir temel formu acamadigi icin
    // sinif abstract degil; override edilmesi gereken metotlar virtual tanimlandi.
    public partial class KayitFormu : XtraForm
    {
        // Duzenlenmekte olan kaydin Id'si; null ise yeni kayit giriliyor
        protected int? SeciliId { get; private set; }

        public KayitFormu()
        {
            InitializeComponent();
            btnYeni.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/actions_add.svg");
            btnKaydet.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/save/save.svg");
            btnSil.ImageOptions.SvgImage = Gorunum.Ikon("svgimages/icon builder/actions_delete.svg");
            foreach (var buton in new[] { btnYeni, btnKaydet, btnSil })
                buton.ImageOptions.SvgImageSize = new Size(16, 16);
        }

        // ---- Turetilen formlarin override ettigi adimlar ----

        protected virtual IList KayitlariGetir() => new List<object>();

        protected virtual int KayitId(object kayit) => 0;

        protected virtual void KolonlariDuzenle() { }

        protected virtual void KaydiGoster(object kayit) { }

        protected virtual void FormuTemizle() { }

        // Kaydi ekler veya gunceller, kaydedilen kaydin Id'sini dondurur
        protected virtual int KaydiKaydet() => 0;

        protected virtual void KaydiSil(int id) { }

        protected virtual string KayitAdi(object kayit) => "Seçili kayıt";

        // ---- Ortak akis ----

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            Listele();
            if (gridViewKayitlar.DataRowCount == 0)
                YeniKayit();
        }

        protected void Listele()
        {
            Islem.Calistir(this, () =>
            {
                gridKayitlar.DataSource = KayitlariGetir();
                Gorunum.IzgarayiBicimle(gridViewKayitlar);
                KolonlariDuzenle();
            });
        }

        private void YeniKayit()
        {
            SeciliId = null;
            btnSil.Enabled = false;
            FormuTemizle();
        }

        private void SatiraGit(int id)
        {
            if (gridKayitlar.DataSource is not IList liste)
                return;

            for (int i = 0; i < liste.Count; i++)
            {
                if (KayitId(liste[i]!) == id)
                {
                    gridViewKayitlar.FocusedRowHandle = gridViewKayitlar.GetRowHandle(i);
                    return;
                }
            }
        }

        private void gridViewKayitlar_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            object? kayit = gridViewKayitlar.GetFocusedRow();
            if (kayit == null)
            {
                YeniKayit();
                return;
            }

            SeciliId = KayitId(kayit);
            btnSil.Enabled = true;
            Islem.Calistir(this, () => KaydiGoster(kayit));
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            gridViewKayitlar.FocusedRowHandle = GridControl.InvalidRowHandle;
            YeniKayit();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            int kaydedilenId = 0;
            if (!Islem.Calistir(this, () => kaydedilenId = KaydiKaydet()))
                return;

            Listele();
            SatiraGit(kaydedilenId);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            object? kayit = gridViewKayitlar.GetFocusedRow();
            if (kayit == null || SeciliId is not int id)
                return;

            if (!Islem.Onayla(this, $"'{KayitAdi(kayit)}' silinsin mi?"))
                return;

            if (Islem.Calistir(this, () => KaydiSil(id)))
                Listele();
        }
    }
}
