namespace OyunKafe.UI
{
    partial class KayitFormu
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
            gridKayitlar = new DevExpress.XtraGrid.GridControl();
            gridViewKayitlar = new DevExpress.XtraGrid.Views.Grid.GridView();
            pnlDetay = new DevExpress.XtraEditors.GroupControl();
            pnlButonlar = new DevExpress.XtraEditors.PanelControl();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            btnYeni = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)gridKayitlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewKayitlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pnlDetay).BeginInit();
            pnlDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).BeginInit();
            pnlButonlar.SuspendLayout();
            SuspendLayout();
            //
            // gridKayitlar
            //
            gridKayitlar.Dock = DockStyle.Fill;
            gridKayitlar.Location = new Point(0, 0);
            gridKayitlar.MainView = gridViewKayitlar;
            gridKayitlar.Name = "gridKayitlar";
            gridKayitlar.Size = new Size(560, 461);
            gridKayitlar.TabIndex = 0;
            gridKayitlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewKayitlar });
            //
            // gridViewKayitlar
            //
            gridViewKayitlar.GridControl = gridKayitlar;
            gridViewKayitlar.Name = "gridViewKayitlar";
            gridViewKayitlar.OptionsBehavior.Editable = false;
            gridViewKayitlar.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridViewKayitlar.OptionsView.ShowAutoFilterRow = true;
            gridViewKayitlar.OptionsView.ShowGroupPanel = false;
            gridViewKayitlar.FocusedRowChanged += gridViewKayitlar_FocusedRowChanged;
            //
            // pnlDetay
            //
            pnlDetay.Controls.Add(pnlButonlar);
            pnlDetay.Dock = DockStyle.Right;
            pnlDetay.Location = new Point(560, 0);
            pnlDetay.Name = "pnlDetay";
            pnlDetay.Size = new Size(340, 461);
            pnlDetay.TabIndex = 1;
            pnlDetay.Text = "Kayıt Bilgileri";
            //
            // pnlButonlar
            //
            pnlButonlar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            pnlButonlar.Controls.Add(btnSil);
            pnlButonlar.Controls.Add(btnKaydet);
            pnlButonlar.Controls.Add(btnYeni);
            pnlButonlar.Dock = DockStyle.Bottom;
            pnlButonlar.Location = new Point(2, 409);
            pnlButonlar.Name = "pnlButonlar";
            pnlButonlar.Size = new Size(336, 50);
            pnlButonlar.TabIndex = 100;
            //
            // btnYeni
            //
            btnYeni.Location = new Point(12, 10);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(100, 30);
            btnYeni.TabIndex = 0;
            btnYeni.Text = "Yeni";
            btnYeni.Click += btnYeni_Click;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(118, 10);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(100, 30);
            btnKaydet.TabIndex = 1;
            btnKaydet.Text = "Kaydet";
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnSil
            //
            btnSil.Location = new Point(224, 10);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 30);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            btnSil.Click += btnSil_Click;
            //
            // KayitFormu
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 461);
            Controls.Add(gridKayitlar);
            Controls.Add(pnlDetay);
            MinimizeBox = false;
            Name = "KayitFormu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kayıt Yönetimi";
            ((System.ComponentModel.ISupportInitialize)gridKayitlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewKayitlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)pnlDetay).EndInit();
            pnlDetay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pnlButonlar).EndInit();
            pnlButonlar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        protected DevExpress.XtraGrid.GridControl gridKayitlar;
        protected DevExpress.XtraGrid.Views.Grid.GridView gridViewKayitlar;
        protected DevExpress.XtraEditors.GroupControl pnlDetay;
        protected DevExpress.XtraEditors.PanelControl pnlButonlar;
        protected DevExpress.XtraEditors.SimpleButton btnSil;
        protected DevExpress.XtraEditors.SimpleButton btnKaydet;
        protected DevExpress.XtraEditors.SimpleButton btnYeni;
    }
}
