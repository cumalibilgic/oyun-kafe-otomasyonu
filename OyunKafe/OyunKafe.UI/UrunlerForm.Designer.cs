namespace OyunKafe.UI
{
    partial class UrunlerForm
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
            lblAd = new DevExpress.XtraEditors.LabelControl();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            lblKategori = new DevExpress.XtraEditors.LabelControl();
            cmbKategori = new DevExpress.XtraEditors.ComboBoxEdit();
            lblFiyat = new DevExpress.XtraEditors.LabelControl();
            spinFiyat = new DevExpress.XtraEditors.SpinEdit();
            lblStok = new DevExpress.XtraEditors.LabelControl();
            spinStok = new DevExpress.XtraEditors.SpinEdit();
            ((System.ComponentModel.ISupportInitialize)pnlDetay).BeginInit();
            pnlDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spinFiyat.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spinStok.Properties).BeginInit();
            SuspendLayout();
            //
            // pnlDetay
            //
            pnlDetay.Controls.Add(spinStok);
            pnlDetay.Controls.Add(lblStok);
            pnlDetay.Controls.Add(spinFiyat);
            pnlDetay.Controls.Add(lblFiyat);
            pnlDetay.Controls.Add(cmbKategori);
            pnlDetay.Controls.Add(lblKategori);
            pnlDetay.Controls.Add(txtAd);
            pnlDetay.Controls.Add(lblAd);
            pnlDetay.Text = "Ürün Bilgileri";
            //
            // lblAd
            //
            lblAd.Location = new Point(16, 44);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(44, 13);
            lblAd.TabIndex = 0;
            lblAd.Text = "Ürün adı:";
            //
            // txtAd
            //
            txtAd.Location = new Point(124, 40);
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 50;
            txtAd.Size = new Size(196, 20);
            txtAd.TabIndex = 1;
            //
            // lblKategori
            //
            lblKategori.Location = new Point(16, 76);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(44, 13);
            lblKategori.TabIndex = 2;
            lblKategori.Text = "Kategori:";
            //
            // cmbKategori
            //
            cmbKategori.Location = new Point(124, 72);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Properties.Items.AddRange(new object[] { "İçecek", "Yiyecek", "Atıştırmalık" });
            cmbKategori.Properties.MaxLength = 30;
            cmbKategori.Size = new Size(196, 20);
            cmbKategori.TabIndex = 3;
            //
            // lblFiyat
            //
            lblFiyat.Location = new Point(16, 108);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(30, 13);
            lblFiyat.TabIndex = 4;
            lblFiyat.Text = "Fiyat:";
            //
            // spinFiyat
            //
            spinFiyat.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spinFiyat.Location = new Point(124, 104);
            spinFiyat.Name = "spinFiyat";
            spinFiyat.Properties.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            spinFiyat.Properties.MaxValue = new decimal(new int[] { 100000, 0, 0, 0 });
            spinFiyat.Size = new Size(110, 20);
            spinFiyat.TabIndex = 5;
            //
            // lblStok
            //
            lblStok.Location = new Point(16, 140);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(60, 13);
            lblStok.TabIndex = 6;
            lblStok.Text = "Stok adedi:";
            //
            // spinStok
            //
            spinStok.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spinStok.Location = new Point(124, 136);
            spinStok.Name = "spinStok";
            spinStok.Properties.IsFloatValue = false;
            spinStok.Properties.MaxValue = new decimal(new int[] { 100000, 0, 0, 0 });
            spinStok.Size = new Size(110, 20);
            spinStok.TabIndex = 7;
            //
            // UrunlerForm
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 461);
            Name = "UrunlerForm";
            Text = "Ürün ve Stok Yönetimi";
            ((System.ComponentModel.ISupportInitialize)pnlDetay).EndInit();
            pnlDetay.ResumeLayout(false);
            pnlDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbKategori.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spinFiyat.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spinStok.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl lblKategori;
        private DevExpress.XtraEditors.ComboBoxEdit cmbKategori;
        private DevExpress.XtraEditors.LabelControl lblFiyat;
        private DevExpress.XtraEditors.SpinEdit spinFiyat;
        private DevExpress.XtraEditors.LabelControl lblStok;
        private DevExpress.XtraEditors.SpinEdit spinStok;
    }
}
