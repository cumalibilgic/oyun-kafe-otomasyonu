namespace OyunKafe.UI
{
    partial class MasalarForm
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
            lblTur = new DevExpress.XtraEditors.LabelControl();
            radioTur = new DevExpress.XtraEditors.RadioGroup();
            lblUcret = new DevExpress.XtraEditors.LabelControl();
            spinUcret = new DevExpress.XtraEditors.SpinEdit();
            lblEkranKarti = new DevExpress.XtraEditors.LabelControl();
            txtEkranKarti = new DevExpress.XtraEditors.TextEdit();
            lblKonsol = new DevExpress.XtraEditors.LabelControl();
            cmbKonsol = new DevExpress.XtraEditors.ComboBoxEdit();
            lblKol = new DevExpress.XtraEditors.LabelControl();
            spinKol = new DevExpress.XtraEditors.SpinEdit();
            lblEkKol = new DevExpress.XtraEditors.LabelControl();
            spinEkKol = new DevExpress.XtraEditors.SpinEdit();
            ((System.ComponentModel.ISupportInitialize)pnlDetay).BeginInit();
            pnlDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)radioTur.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spinUcret.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEkranKarti.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbKonsol.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spinKol.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spinEkKol.Properties).BeginInit();
            SuspendLayout();
            //
            // pnlDetay
            //
            pnlDetay.Controls.Add(spinEkKol);
            pnlDetay.Controls.Add(lblEkKol);
            pnlDetay.Controls.Add(spinKol);
            pnlDetay.Controls.Add(lblKol);
            pnlDetay.Controls.Add(cmbKonsol);
            pnlDetay.Controls.Add(lblKonsol);
            pnlDetay.Controls.Add(txtEkranKarti);
            pnlDetay.Controls.Add(lblEkranKarti);
            pnlDetay.Controls.Add(spinUcret);
            pnlDetay.Controls.Add(lblUcret);
            pnlDetay.Controls.Add(radioTur);
            pnlDetay.Controls.Add(lblTur);
            pnlDetay.Controls.Add(txtAd);
            pnlDetay.Controls.Add(lblAd);
            pnlDetay.Text = "Masa Bilgileri";
            //
            // lblAd
            //
            lblAd.Location = new Point(16, 44);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(46, 13);
            lblAd.TabIndex = 0;
            lblAd.Text = "Masa adı:";
            //
            // txtAd
            //
            txtAd.Location = new Point(124, 40);
            txtAd.Name = "txtAd";
            txtAd.Properties.MaxLength = 50;
            txtAd.Size = new Size(196, 20);
            txtAd.TabIndex = 1;
            //
            // lblTur
            //
            lblTur.Location = new Point(16, 78);
            lblTur.Name = "lblTur";
            lblTur.Size = new Size(55, 13);
            lblTur.TabIndex = 2;
            lblTur.Text = "Masa türü:";
            //
            // radioTur
            //
            radioTur.EditValue = "PC";
            radioTur.Location = new Point(124, 70);
            radioTur.Name = "radioTur";
            radioTur.Properties.Columns = 2;
            radioTur.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem("PC", "PC"), new DevExpress.XtraEditors.Controls.RadioGroupItem("PlayStation", "PlayStation") });
            radioTur.Size = new Size(196, 28);
            radioTur.TabIndex = 3;
            radioTur.EditValueChanged += radioTur_EditValueChanged;
            //
            // lblUcret
            //
            lblUcret.Location = new Point(16, 114);
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(68, 13);
            lblUcret.TabIndex = 4;
            lblUcret.Text = "Saatlik ücret:";
            //
            // spinUcret
            //
            spinUcret.EditValue = new decimal(new int[] { 40, 0, 0, 0 });
            spinUcret.Location = new Point(124, 110);
            spinUcret.Name = "spinUcret";
            spinUcret.Properties.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            spinUcret.Properties.MaxValue = new decimal(new int[] { 10000, 0, 0, 0 });
            spinUcret.Size = new Size(110, 20);
            spinUcret.TabIndex = 5;
            //
            // lblEkranKarti
            //
            lblEkranKarti.Location = new Point(16, 148);
            lblEkranKarti.Name = "lblEkranKarti";
            lblEkranKarti.Size = new Size(57, 13);
            lblEkranKarti.TabIndex = 6;
            lblEkranKarti.Text = "Ekran kartı:";
            //
            // txtEkranKarti
            //
            txtEkranKarti.Location = new Point(124, 144);
            txtEkranKarti.Name = "txtEkranKarti";
            txtEkranKarti.Properties.MaxLength = 50;
            txtEkranKarti.Size = new Size(196, 20);
            txtEkranKarti.TabIndex = 7;
            //
            // lblKonsol
            //
            lblKonsol.Location = new Point(16, 148);
            lblKonsol.Name = "lblKonsol";
            lblKonsol.Size = new Size(70, 13);
            lblKonsol.TabIndex = 8;
            lblKonsol.Text = "Konsol modeli:";
            //
            // cmbKonsol
            //
            cmbKonsol.EditValue = "PS5";
            cmbKonsol.Location = new Point(124, 144);
            cmbKonsol.Name = "cmbKonsol";
            cmbKonsol.Properties.Items.AddRange(new object[] { "PS5", "PS5 Pro", "PS4", "PS4 Pro" });
            cmbKonsol.Properties.MaxLength = 20;
            cmbKonsol.Size = new Size(110, 20);
            cmbKonsol.TabIndex = 9;
            //
            // lblKol
            //
            lblKol.Location = new Point(16, 180);
            lblKol.Name = "lblKol";
            lblKol.Size = new Size(50, 13);
            lblKol.TabIndex = 10;
            lblKol.Text = "Kol sayısı:";
            //
            // spinKol
            //
            spinKol.EditValue = new decimal(new int[] { 2, 0, 0, 0 });
            spinKol.Location = new Point(124, 176);
            spinKol.Name = "spinKol";
            spinKol.Properties.IsFloatValue = false;
            spinKol.Properties.MaxValue = new decimal(new int[] { 4, 0, 0, 0 });
            spinKol.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            spinKol.Size = new Size(110, 20);
            spinKol.TabIndex = 11;
            //
            // lblEkKol
            //
            lblEkKol.Location = new Point(16, 212);
            lblEkKol.Name = "lblEkKol";
            lblEkKol.Size = new Size(90, 13);
            lblEkKol.TabIndex = 12;
            lblEkKol.Text = "Ek kol ücreti (saat):";
            //
            // spinEkKol
            //
            spinEkKol.EditValue = new decimal(new int[] { 20, 0, 0, 0 });
            spinEkKol.Location = new Point(124, 208);
            spinEkKol.Name = "spinEkKol";
            spinEkKol.Properties.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            spinEkKol.Properties.MaxValue = new decimal(new int[] { 1000, 0, 0, 0 });
            spinEkKol.Size = new Size(110, 20);
            spinEkKol.TabIndex = 13;
            //
            // MasalarForm
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 461);
            Name = "MasalarForm";
            Text = "Masa Yönetimi";
            ((System.ComponentModel.ISupportInitialize)pnlDetay).EndInit();
            pnlDetay.ResumeLayout(false);
            pnlDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)radioTur.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spinUcret.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEkranKarti.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbKonsol.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spinKol.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spinEkKol.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAd;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl lblTur;
        private DevExpress.XtraEditors.RadioGroup radioTur;
        private DevExpress.XtraEditors.LabelControl lblUcret;
        private DevExpress.XtraEditors.SpinEdit spinUcret;
        private DevExpress.XtraEditors.LabelControl lblEkranKarti;
        private DevExpress.XtraEditors.TextEdit txtEkranKarti;
        private DevExpress.XtraEditors.LabelControl lblKonsol;
        private DevExpress.XtraEditors.ComboBoxEdit cmbKonsol;
        private DevExpress.XtraEditors.LabelControl lblKol;
        private DevExpress.XtraEditors.SpinEdit spinKol;
        private DevExpress.XtraEditors.LabelControl lblEkKol;
        private DevExpress.XtraEditors.SpinEdit spinEkKol;
    }
}
