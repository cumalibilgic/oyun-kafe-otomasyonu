namespace OyunKafe.UI
{
    partial class HesapForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMasa = new DevExpress.XtraEditors.LabelControl();
            lblSureBaslik = new DevExpress.XtraEditors.LabelControl();
            lblSure = new DevExpress.XtraEditors.LabelControl();
            lblMasaUcretiBaslik = new DevExpress.XtraEditors.LabelControl();
            lblMasaUcreti = new DevExpress.XtraEditors.LabelControl();
            lblSiparislerBaslik = new DevExpress.XtraEditors.LabelControl();
            lblSiparisler = new DevExpress.XtraEditors.LabelControl();
            lblToplam = new DevExpress.XtraEditors.LabelControl();
            lblOdeme = new DevExpress.XtraEditors.LabelControl();
            radioOdeme = new DevExpress.XtraEditors.RadioGroup();
            chkFis = new DevExpress.XtraEditors.CheckEdit();
            btnHesabiAl = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)radioOdeme.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chkFis.Properties).BeginInit();
            SuspendLayout();
            //
            // lblMasa
            //
            lblMasa.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMasa.Appearance.Options.UseFont = true;
            lblMasa.Location = new Point(16, 14);
            lblMasa.Name = "lblMasa";
            lblMasa.Size = new Size(60, 13);
            lblMasa.TabIndex = 0;
            lblMasa.Text = "Masa";
            //
            // lblSureBaslik
            //
            lblSureBaslik.Location = new Point(16, 56);
            lblSureBaslik.Name = "lblSureBaslik";
            lblSureBaslik.Size = new Size(90, 13);
            lblSureBaslik.TabIndex = 1;
            lblSureBaslik.Text = "Geçen süre:";
            //
            // lblSure
            //
            lblSure.Location = new Point(120, 56);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(90, 13);
            lblSure.TabIndex = 2;
            lblSure.Text = "-";
            //
            // lblMasaUcretiBaslik
            //
            lblMasaUcretiBaslik.Location = new Point(16, 80);
            lblMasaUcretiBaslik.Name = "lblMasaUcretiBaslik";
            lblMasaUcretiBaslik.Size = new Size(90, 13);
            lblMasaUcretiBaslik.TabIndex = 3;
            lblMasaUcretiBaslik.Text = "Masa ücreti:";
            //
            // lblMasaUcreti
            //
            lblMasaUcreti.Location = new Point(120, 80);
            lblMasaUcreti.Name = "lblMasaUcreti";
            lblMasaUcreti.Size = new Size(90, 13);
            lblMasaUcreti.TabIndex = 4;
            lblMasaUcreti.Text = "-";
            //
            // lblSiparislerBaslik
            //
            lblSiparislerBaslik.Location = new Point(16, 104);
            lblSiparislerBaslik.Name = "lblSiparislerBaslik";
            lblSiparislerBaslik.Size = new Size(90, 13);
            lblSiparislerBaslik.TabIndex = 5;
            lblSiparislerBaslik.Text = "Siparişler:";
            //
            // lblSiparisler
            //
            lblSiparisler.Location = new Point(120, 104);
            lblSiparisler.Name = "lblSiparisler";
            lblSiparisler.Size = new Size(90, 13);
            lblSiparisler.TabIndex = 6;
            lblSiparisler.Text = "-";
            //
            // lblToplam
            //
            lblToplam.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblToplam.Appearance.Options.UseFont = true;
            lblToplam.Location = new Point(16, 132);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(120, 13);
            lblToplam.TabIndex = 7;
            lblToplam.Text = "Toplam: -";
            //
            // lblOdeme
            //
            lblOdeme.Location = new Point(16, 180);
            lblOdeme.Name = "lblOdeme";
            lblOdeme.Size = new Size(90, 13);
            lblOdeme.TabIndex = 8;
            lblOdeme.Text = "Ödeme türü:";
            //
            // radioOdeme
            //
            radioOdeme.EditValue = 0;
            radioOdeme.Location = new Point(120, 170);
            radioOdeme.Name = "radioOdeme";
            radioOdeme.Properties.Columns = 2;
            radioOdeme.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] { new DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Nakit"), new DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Kart") });
            radioOdeme.Size = new Size(204, 34);
            radioOdeme.TabIndex = 9;
            //
            // chkFis
            //
            chkFis.Location = new Point(118, 214);
            chkFis.Name = "chkFis";
            chkFis.Properties.Caption = "Fişi PDF olarak kaydet";
            chkFis.Size = new Size(206, 20);
            chkFis.TabIndex = 12;
            //
            // btnHesabiAl
            //
            btnHesabiAl.DialogResult = DialogResult.OK;
            btnHesabiAl.Location = new Point(120, 248);
            btnHesabiAl.Name = "btnHesabiAl";
            btnHesabiAl.Size = new Size(110, 30);
            btnHesabiAl.TabIndex = 10;
            btnHesabiAl.Text = "Hesabı Al";
            //
            // btnVazgec
            //
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(236, 248);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(88, 30);
            btnVazgec.TabIndex = 11;
            btnVazgec.Text = "Vazgeç";
            //
            // HesapForm
            //
            AcceptButton = btnHesabiAl;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new Size(340, 294);
            Controls.Add(btnVazgec);
            Controls.Add(btnHesabiAl);
            Controls.Add(chkFis);
            Controls.Add(radioOdeme);
            Controls.Add(lblOdeme);
            Controls.Add(lblToplam);
            Controls.Add(lblSiparisler);
            Controls.Add(lblSiparislerBaslik);
            Controls.Add(lblMasaUcreti);
            Controls.Add(lblMasaUcretiBaslik);
            Controls.Add(lblSure);
            Controls.Add(lblSureBaslik);
            Controls.Add(lblMasa);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "HesapForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Hesap";
            ((System.ComponentModel.ISupportInitialize)radioOdeme.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)chkFis.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblMasa;
        private DevExpress.XtraEditors.LabelControl lblSureBaslik;
        private DevExpress.XtraEditors.LabelControl lblSure;
        private DevExpress.XtraEditors.LabelControl lblMasaUcretiBaslik;
        private DevExpress.XtraEditors.LabelControl lblMasaUcreti;
        private DevExpress.XtraEditors.LabelControl lblSiparislerBaslik;
        private DevExpress.XtraEditors.LabelControl lblSiparisler;
        private DevExpress.XtraEditors.LabelControl lblToplam;
        private DevExpress.XtraEditors.LabelControl lblOdeme;
        private DevExpress.XtraEditors.RadioGroup radioOdeme;
        private DevExpress.XtraEditors.CheckEdit chkFis;
        private DevExpress.XtraEditors.SimpleButton btnHesabiAl;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
