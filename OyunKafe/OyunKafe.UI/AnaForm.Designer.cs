namespace OyunKafe.UI
{
    partial class AnaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnYenile = new DevExpress.XtraBars.BarButtonItem();
            btnMasalar = new DevExpress.XtraBars.BarButtonItem();
            btnUrunler = new DevExpress.XtraBars.BarButtonItem();
            btnMusteriler = new DevExpress.XtraBars.BarButtonItem();
            btnRapor = new DevExpress.XtraBars.BarButtonItem();
            skinDropDownButtonItem1 = new DevExpress.XtraBars.SkinDropDownButtonItem();
            skinPaletteRibbonGalleryBarItem1 = new DevExpress.XtraBars.SkinPaletteRibbonGalleryBarItem();
            barDurum = new DevExpress.XtraBars.BarStaticItem();
            barSaat = new DevExpress.XtraBars.BarStaticItem();
            ribbonPageAna = new DevExpress.XtraBars.Ribbon.RibbonPage();
            rpgMasalar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgYonetim = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgRapor = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            rpgGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonStatusBar1 = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            tileMasalar = new DevExpress.XtraEditors.TileControl();
            grpOturum = new DevExpress.XtraEditors.GroupControl();
            btnKapat = new DevExpress.XtraEditors.SimpleButton();
            lblToplam = new DevExpress.XtraEditors.LabelControl();
            btnSiparisSil = new DevExpress.XtraEditors.SimpleButton();
            gridSiparis = new DevExpress.XtraGrid.GridControl();
            gridViewSiparis = new DevExpress.XtraGrid.Views.Grid.GridView();
            colUrun = new DevExpress.XtraGrid.Columns.GridColumn();
            colAdet = new DevExpress.XtraGrid.Columns.GridColumn();
            colBirimFiyat = new DevExpress.XtraGrid.Columns.GridColumn();
            colTutar = new DevExpress.XtraGrid.Columns.GridColumn();
            btnSiparisEkle = new DevExpress.XtraEditors.SimpleButton();
            spinAdet = new DevExpress.XtraEditors.SpinEdit();
            lookUrun = new DevExpress.XtraEditors.LookUpEdit();
            lblUrun = new DevExpress.XtraEditors.LabelControl();
            lblMasaUcreti = new DevExpress.XtraEditors.LabelControl();
            lblMasaUcretiBaslik = new DevExpress.XtraEditors.LabelControl();
            lblSure = new DevExpress.XtraEditors.LabelControl();
            lblSureBaslik = new DevExpress.XtraEditors.LabelControl();
            lblBaslangic = new DevExpress.XtraEditors.LabelControl();
            lblBaslangicBaslik = new DevExpress.XtraEditors.LabelControl();
            btnBaslat = new DevExpress.XtraEditors.SimpleButton();
            lookMusteri = new DevExpress.XtraEditors.LookUpEdit();
            lblMusteri = new DevExpress.XtraEditors.LabelControl();
            lblMasaBilgi = new DevExpress.XtraEditors.LabelControl();
            lblMasaBaslik = new DevExpress.XtraEditors.LabelControl();
            timerYenile = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpOturum).BeginInit();
            grpOturum.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridSiparis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewSiparis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spinAdet.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lookUrun.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lookMusteri.Properties).BeginInit();
            SuspendLayout();
            //
            // ribbonControl1
            //
            ribbonControl1.ExpandCollapseItem.Id = 0;
            ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl1.ExpandCollapseItem, btnYenile, btnMasalar, btnUrunler, btnMusteriler, btnRapor, skinDropDownButtonItem1, skinPaletteRibbonGalleryBarItem1, barDurum, barSaat });
            ribbonControl1.Location = new Point(0, 0);
            ribbonControl1.MaxItemId = 10;
            ribbonControl1.Name = "ribbonControl1";
            ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPageAna });
            ribbonControl1.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl1.Size = new Size(1180, 158);
            ribbonControl1.StatusBar = ribbonStatusBar1;
            ribbonControl1.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Hidden;
            //
            // btnYenile
            //
            btnYenile.Caption = "Yenile";
            btnYenile.Id = 1;
            btnYenile.Name = "btnYenile";
            btnYenile.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYenile.ItemClick += btnYenile_ItemClick;
            //
            // btnMasalar
            //
            btnMasalar.Caption = "Masalar";
            btnMasalar.Id = 2;
            btnMasalar.Name = "btnMasalar";
            btnMasalar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnMasalar.ItemClick += btnMasalar_ItemClick;
            //
            // btnUrunler
            //
            btnUrunler.Caption = "Ürünler";
            btnUrunler.Id = 3;
            btnUrunler.Name = "btnUrunler";
            btnUrunler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnUrunler.ItemClick += btnUrunler_ItemClick;
            //
            // btnMusteriler
            //
            btnMusteriler.Caption = "Müşteriler";
            btnMusteriler.Id = 4;
            btnMusteriler.Name = "btnMusteriler";
            btnMusteriler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnMusteriler.ItemClick += btnMusteriler_ItemClick;
            //
            // btnRapor
            //
            btnRapor.Caption = "Günlük Rapor";
            btnRapor.Id = 5;
            btnRapor.Name = "btnRapor";
            btnRapor.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnRapor.ItemClick += btnRapor_ItemClick;
            //
            // skinDropDownButtonItem1
            //
            skinDropDownButtonItem1.Id = 6;
            skinDropDownButtonItem1.Name = "skinDropDownButtonItem1";
            //
            // skinPaletteRibbonGalleryBarItem1
            //
            skinPaletteRibbonGalleryBarItem1.Caption = "Renk Paleti";
            skinPaletteRibbonGalleryBarItem1.Id = 7;
            skinPaletteRibbonGalleryBarItem1.Name = "skinPaletteRibbonGalleryBarItem1";
            //
            // barDurum
            //
            barDurum.Caption = "Masalar yükleniyor...";
            barDurum.Id = 8;
            barDurum.Name = "barDurum";
            //
            // barSaat
            //
            barSaat.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            barSaat.Caption = "--:--";
            barSaat.Id = 9;
            barSaat.Name = "barSaat";
            //
            // ribbonPageAna
            //
            ribbonPageAna.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgMasalar, rpgYonetim, rpgRapor, rpgGorunum });
            ribbonPageAna.Name = "ribbonPageAna";
            ribbonPageAna.Text = "Ana Sayfa";
            //
            // rpgMasalar
            //
            rpgMasalar.ItemLinks.Add(btnYenile);
            rpgMasalar.Name = "rpgMasalar";
            rpgMasalar.Text = "Salon";
            //
            // rpgYonetim
            //
            rpgYonetim.ItemLinks.Add(btnMasalar);
            rpgYonetim.ItemLinks.Add(btnUrunler);
            rpgYonetim.ItemLinks.Add(btnMusteriler);
            rpgYonetim.Name = "rpgYonetim";
            rpgYonetim.Text = "Yönetim";
            //
            // rpgRapor
            //
            rpgRapor.ItemLinks.Add(btnRapor);
            rpgRapor.Name = "rpgRapor";
            rpgRapor.Text = "Rapor";
            //
            // rpgGorunum
            //
            rpgGorunum.ItemLinks.Add(skinDropDownButtonItem1);
            rpgGorunum.ItemLinks.Add(skinPaletteRibbonGalleryBarItem1);
            rpgGorunum.Name = "rpgGorunum";
            rpgGorunum.Text = "Görünüm";
            //
            // ribbonStatusBar1
            //
            ribbonStatusBar1.ItemLinks.Add(barDurum);
            ribbonStatusBar1.ItemLinks.Add(barSaat);
            ribbonStatusBar1.Location = new Point(0, 696);
            ribbonStatusBar1.Name = "ribbonStatusBar1";
            ribbonStatusBar1.Ribbon = ribbonControl1;
            ribbonStatusBar1.Size = new Size(1180, 24);
            //
            // tileMasalar
            //
            tileMasalar.AllowSelectedItem = true;
            tileMasalar.Dock = DockStyle.Fill;
            tileMasalar.ItemSize = 110;
            tileMasalar.Location = new Point(0, 158);
            tileMasalar.Name = "tileMasalar";
            tileMasalar.Orientation = Orientation.Vertical;
            tileMasalar.ShowGroupText = true;
            tileMasalar.Size = new Size(780, 538);
            tileMasalar.TabIndex = 0;
            tileMasalar.ItemClick += tileMasalar_ItemClick;
            //
            // grpOturum
            //
            grpOturum.Controls.Add(btnKapat);
            grpOturum.Controls.Add(lblToplam);
            grpOturum.Controls.Add(btnSiparisSil);
            grpOturum.Controls.Add(gridSiparis);
            grpOturum.Controls.Add(btnSiparisEkle);
            grpOturum.Controls.Add(spinAdet);
            grpOturum.Controls.Add(lookUrun);
            grpOturum.Controls.Add(lblUrun);
            grpOturum.Controls.Add(lblMasaUcreti);
            grpOturum.Controls.Add(lblMasaUcretiBaslik);
            grpOturum.Controls.Add(lblSure);
            grpOturum.Controls.Add(lblSureBaslik);
            grpOturum.Controls.Add(lblBaslangic);
            grpOturum.Controls.Add(lblBaslangicBaslik);
            grpOturum.Controls.Add(btnBaslat);
            grpOturum.Controls.Add(lookMusteri);
            grpOturum.Controls.Add(lblMusteri);
            grpOturum.Controls.Add(lblMasaBilgi);
            grpOturum.Controls.Add(lblMasaBaslik);
            grpOturum.Dock = DockStyle.Right;
            grpOturum.Location = new Point(780, 158);
            grpOturum.Name = "grpOturum";
            grpOturum.Size = new Size(400, 538);
            grpOturum.TabIndex = 1;
            grpOturum.Text = "Oturum Detayı";
            //
            // lblMasaBaslik
            //
            lblMasaBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMasaBaslik.Appearance.Options.UseFont = true;
            lblMasaBaslik.Location = new Point(14, 34);
            lblMasaBaslik.Name = "lblMasaBaslik";
            lblMasaBaslik.Size = new Size(140, 30);
            lblMasaBaslik.TabIndex = 0;
            lblMasaBaslik.Text = "Masa seçin";
            //
            // lblMasaBilgi
            //
            lblMasaBilgi.Location = new Point(14, 70);
            lblMasaBilgi.Name = "lblMasaBilgi";
            lblMasaBilgi.Size = new Size(240, 13);
            lblMasaBilgi.TabIndex = 1;
            lblMasaBilgi.Text = "Soldaki kartlardan bir masaya tıklayın.";
            //
            // lblMusteri
            //
            lblMusteri.Location = new Point(14, 104);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Size = new Size(40, 13);
            lblMusteri.TabIndex = 2;
            lblMusteri.Text = "Müşteri:";
            //
            // lookMusteri
            //
            lookMusteri.Location = new Point(100, 100);
            lookMusteri.Name = "lookMusteri";
            lookMusteri.Properties.NullText = "(Misafir)";
            lookMusteri.Size = new Size(170, 20);
            lookMusteri.TabIndex = 3;
            //
            // btnBaslat
            //
            btnBaslat.Location = new Point(278, 97);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(108, 26);
            btnBaslat.TabIndex = 4;
            btnBaslat.Text = "Oturum Başlat";
            btnBaslat.Click += btnBaslat_Click;
            //
            // lblBaslangicBaslik
            //
            lblBaslangicBaslik.Location = new Point(14, 138);
            lblBaslangicBaslik.Name = "lblBaslangicBaslik";
            lblBaslangicBaslik.Size = new Size(52, 13);
            lblBaslangicBaslik.TabIndex = 5;
            lblBaslangicBaslik.Text = "Başlangıç:";
            //
            // lblBaslangic
            //
            lblBaslangic.Location = new Point(100, 138);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(4, 13);
            lblBaslangic.TabIndex = 6;
            lblBaslangic.Text = "-";
            //
            // lblSureBaslik
            //
            lblSureBaslik.Location = new Point(14, 160);
            lblSureBaslik.Name = "lblSureBaslik";
            lblSureBaslik.Size = new Size(58, 13);
            lblSureBaslik.TabIndex = 7;
            lblSureBaslik.Text = "Geçen süre:";
            //
            // lblSure
            //
            lblSure.Location = new Point(100, 160);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(4, 13);
            lblSure.TabIndex = 8;
            lblSure.Text = "-";
            //
            // lblMasaUcretiBaslik
            //
            lblMasaUcretiBaslik.Location = new Point(14, 182);
            lblMasaUcretiBaslik.Name = "lblMasaUcretiBaslik";
            lblMasaUcretiBaslik.Size = new Size(62, 13);
            lblMasaUcretiBaslik.TabIndex = 9;
            lblMasaUcretiBaslik.Text = "Masa ücreti:";
            //
            // lblMasaUcreti
            //
            lblMasaUcreti.Location = new Point(100, 182);
            lblMasaUcreti.Name = "lblMasaUcreti";
            lblMasaUcreti.Size = new Size(4, 13);
            lblMasaUcreti.TabIndex = 10;
            lblMasaUcreti.Text = "-";
            //
            // lblUrun
            //
            lblUrun.Location = new Point(14, 220);
            lblUrun.Name = "lblUrun";
            lblUrun.Size = new Size(41, 13);
            lblUrun.TabIndex = 11;
            lblUrun.Text = "Sipariş:";
            //
            // lookUrun
            //
            lookUrun.Location = new Point(100, 216);
            lookUrun.Name = "lookUrun";
            lookUrun.Properties.NullText = "Ürün seçin";
            lookUrun.Size = new Size(150, 20);
            lookUrun.TabIndex = 12;
            //
            // spinAdet
            //
            spinAdet.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            spinAdet.Location = new Point(256, 216);
            spinAdet.Name = "spinAdet";
            spinAdet.Properties.IsFloatValue = false;
            spinAdet.Properties.MaxValue = new decimal(new int[] { 99, 0, 0, 0 });
            spinAdet.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spinAdet.Size = new Size(50, 20);
            spinAdet.TabIndex = 13;
            //
            // btnSiparisEkle
            //
            btnSiparisEkle.Location = new Point(312, 214);
            btnSiparisEkle.Name = "btnSiparisEkle";
            btnSiparisEkle.Size = new Size(74, 24);
            btnSiparisEkle.TabIndex = 14;
            btnSiparisEkle.Text = "Ekle";
            btnSiparisEkle.Click += btnSiparisEkle_Click;
            //
            // gridSiparis
            //
            gridSiparis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridSiparis.Location = new Point(14, 246);
            gridSiparis.MainView = gridViewSiparis;
            gridSiparis.Name = "gridSiparis";
            gridSiparis.Size = new Size(372, 170);
            gridSiparis.TabIndex = 15;
            gridSiparis.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewSiparis });
            //
            // gridViewSiparis
            //
            gridViewSiparis.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] { colUrun, colAdet, colBirimFiyat, colTutar });
            gridViewSiparis.GridControl = gridSiparis;
            gridViewSiparis.Name = "gridViewSiparis";
            gridViewSiparis.OptionsBehavior.Editable = false;
            gridViewSiparis.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridViewSiparis.OptionsView.ShowGroupPanel = false;
            gridViewSiparis.OptionsView.ShowIndicator = false;
            //
            // colUrun
            //
            colUrun.Caption = "Ürün";
            colUrun.FieldName = "UrunAdi";
            colUrun.Name = "colUrun";
            colUrun.Visible = true;
            colUrun.VisibleIndex = 0;
            colUrun.Width = 140;
            //
            // colAdet
            //
            colAdet.Caption = "Adet";
            colAdet.FieldName = "Adet";
            colAdet.Name = "colAdet";
            colAdet.Visible = true;
            colAdet.VisibleIndex = 1;
            colAdet.Width = 50;
            //
            // colBirimFiyat
            //
            colBirimFiyat.Caption = "Birim Fiyat";
            colBirimFiyat.DisplayFormat.FormatString = "c2";
            colBirimFiyat.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colBirimFiyat.FieldName = "BirimFiyat";
            colBirimFiyat.Name = "colBirimFiyat";
            colBirimFiyat.Visible = true;
            colBirimFiyat.VisibleIndex = 2;
            colBirimFiyat.Width = 80;
            //
            // colTutar
            //
            colTutar.Caption = "Tutar";
            colTutar.DisplayFormat.FormatString = "c2";
            colTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colTutar.FieldName = "Tutar";
            colTutar.Name = "colTutar";
            colTutar.Visible = true;
            colTutar.VisibleIndex = 3;
            colTutar.Width = 80;
            //
            // btnSiparisSil
            //
            btnSiparisSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSiparisSil.Location = new Point(14, 424);
            btnSiparisSil.Name = "btnSiparisSil";
            btnSiparisSil.Size = new Size(140, 24);
            btnSiparisSil.TabIndex = 16;
            btnSiparisSil.Text = "Seçili Siparişi Sil";
            btnSiparisSil.Click += btnSiparisSil_Click;
            //
            // lblToplam
            //
            lblToplam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblToplam.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblToplam.Appearance.Options.UseFont = true;
            lblToplam.Location = new Point(14, 456);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(120, 25);
            lblToplam.TabIndex = 17;
            lblToplam.Text = "Toplam: -";
            //
            // btnKapat
            //
            btnKapat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnKapat.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKapat.Appearance.Options.UseFont = true;
            btnKapat.Location = new Point(14, 490);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(372, 36);
            btnKapat.TabIndex = 18;
            btnKapat.Text = "Oturumu Kapat ve Hesabı Al";
            btnKapat.Click += btnKapat_Click;
            //
            // timerYenile
            //
            timerYenile.Interval = 30000;
            timerYenile.Tick += timerYenile_Tick;
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 720);
            Controls.Add(tileMasalar);
            Controls.Add(grpOturum);
            Controls.Add(ribbonStatusBar1);
            Controls.Add(ribbonControl1);
            MinimumSize = new Size(900, 600);
            Name = "AnaForm";
            Ribbon = ribbonControl1;
            StartPosition = FormStartPosition.CenterScreen;
            StatusBar = ribbonStatusBar1;
            Text = "Oyun Kafe Otomasyonu";
            WindowState = FormWindowState.Maximized;
            Load += AnaForm_Load;
            ((System.ComponentModel.ISupportInitialize)ribbonControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpOturum).EndInit();
            grpOturum.ResumeLayout(false);
            grpOturum.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridSiparis).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewSiparis).EndInit();
            ((System.ComponentModel.ISupportInitialize)spinAdet.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lookUrun.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lookMusteri.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageAna;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgMasalar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgYonetim;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgRapor;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgGorunum;
        private DevExpress.XtraBars.BarButtonItem btnYenile;
        private DevExpress.XtraBars.BarButtonItem btnMasalar;
        private DevExpress.XtraBars.BarButtonItem btnUrunler;
        private DevExpress.XtraBars.BarButtonItem btnMusteriler;
        private DevExpress.XtraBars.BarButtonItem btnRapor;
        private DevExpress.XtraBars.SkinDropDownButtonItem skinDropDownButtonItem1;
        private DevExpress.XtraBars.SkinPaletteRibbonGalleryBarItem skinPaletteRibbonGalleryBarItem1;
        private DevExpress.XtraBars.BarStaticItem barDurum;
        private DevExpress.XtraBars.BarStaticItem barSaat;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar1;
        private DevExpress.XtraEditors.TileControl tileMasalar;
        private DevExpress.XtraEditors.GroupControl grpOturum;
        private DevExpress.XtraEditors.LabelControl lblMasaBaslik;
        private DevExpress.XtraEditors.LabelControl lblMasaBilgi;
        private DevExpress.XtraEditors.LabelControl lblMusteri;
        private DevExpress.XtraEditors.LookUpEdit lookMusteri;
        private DevExpress.XtraEditors.SimpleButton btnBaslat;
        private DevExpress.XtraEditors.LabelControl lblBaslangicBaslik;
        private DevExpress.XtraEditors.LabelControl lblBaslangic;
        private DevExpress.XtraEditors.LabelControl lblSureBaslik;
        private DevExpress.XtraEditors.LabelControl lblSure;
        private DevExpress.XtraEditors.LabelControl lblMasaUcretiBaslik;
        private DevExpress.XtraEditors.LabelControl lblMasaUcreti;
        private DevExpress.XtraEditors.LabelControl lblUrun;
        private DevExpress.XtraEditors.LookUpEdit lookUrun;
        private DevExpress.XtraEditors.SpinEdit spinAdet;
        private DevExpress.XtraEditors.SimpleButton btnSiparisEkle;
        private DevExpress.XtraGrid.GridControl gridSiparis;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewSiparis;
        private DevExpress.XtraGrid.Columns.GridColumn colUrun;
        private DevExpress.XtraGrid.Columns.GridColumn colAdet;
        private DevExpress.XtraGrid.Columns.GridColumn colBirimFiyat;
        private DevExpress.XtraGrid.Columns.GridColumn colTutar;
        private DevExpress.XtraEditors.SimpleButton btnSiparisSil;
        private DevExpress.XtraEditors.LabelControl lblToplam;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
        private System.Windows.Forms.Timer timerYenile;
    }
}
