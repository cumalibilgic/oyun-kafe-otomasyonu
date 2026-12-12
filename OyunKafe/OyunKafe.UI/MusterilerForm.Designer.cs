namespace OyunKafe.UI
{
    partial class MusterilerForm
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
            lblAdSoyad = new DevExpress.XtraEditors.LabelControl();
            txtAdSoyad = new DevExpress.XtraEditors.TextEdit();
            lblTelefon = new DevExpress.XtraEditors.LabelControl();
            txtTelefon = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)pnlDetay).BeginInit();
            pnlDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtAdSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
            SuspendLayout();
            //
            // pnlDetay
            //
            pnlDetay.Controls.Add(txtTelefon);
            pnlDetay.Controls.Add(lblTelefon);
            pnlDetay.Controls.Add(txtAdSoyad);
            pnlDetay.Controls.Add(lblAdSoyad);
            pnlDetay.Text = "Müşteri Bilgileri";
            //
            // lblAdSoyad
            //
            lblAdSoyad.Location = new Point(16, 44);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(48, 13);
            lblAdSoyad.TabIndex = 0;
            lblAdSoyad.Text = "Ad soyad:";
            //
            // txtAdSoyad
            //
            txtAdSoyad.Location = new Point(124, 40);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Properties.MaxLength = 100;
            txtAdSoyad.Size = new Size(196, 20);
            txtAdSoyad.TabIndex = 1;
            //
            // lblTelefon
            //
            lblTelefon.Location = new Point(16, 76);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(40, 13);
            lblTelefon.TabIndex = 2;
            lblTelefon.Text = "Telefon:";
            //
            // txtTelefon
            //
            txtTelefon.Location = new Point(124, 72);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Properties.MaxLength = 20;
            txtTelefon.Properties.NullValuePrompt = "0555 123 45 67";
            txtTelefon.Size = new Size(196, 20);
            txtTelefon.TabIndex = 3;
            //
            // MusterilerForm
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 461);
            Name = "MusterilerForm";
            Text = "Müşteri Yönetimi";
            ((System.ComponentModel.ISupportInitialize)pnlDetay).EndInit();
            pnlDetay.ResumeLayout(false);
            pnlDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtAdSoyad.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblAdSoyad;
        private DevExpress.XtraEditors.TextEdit txtAdSoyad;
        private DevExpress.XtraEditors.LabelControl lblTelefon;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
    }
}
