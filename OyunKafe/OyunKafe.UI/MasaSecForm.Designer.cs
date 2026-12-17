namespace OyunKafe.UI
{
    partial class MasaSecForm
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
            lblBilgi = new DevExpress.XtraEditors.LabelControl();
            listMasalar = new DevExpress.XtraEditors.ImageListBoxControl();
            btnTasi = new DevExpress.XtraEditors.SimpleButton();
            btnVazgec = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)listMasalar).BeginInit();
            SuspendLayout();
            //
            // lblBilgi
            //
            lblBilgi.Location = new Point(14, 14);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(200, 13);
            lblBilgi.TabIndex = 0;
            lblBilgi.Text = "Oturum hangi masaya taşınsın?";
            //
            // listMasalar
            //
            listMasalar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listMasalar.Location = new Point(14, 38);
            listMasalar.Name = "listMasalar";
            listMasalar.Size = new Size(392, 190);
            listMasalar.TabIndex = 1;
            listMasalar.DoubleClick += listMasalar_DoubleClick;
            //
            // btnTasi
            //
            btnTasi.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnTasi.DialogResult = DialogResult.OK;
            btnTasi.Location = new Point(204, 240);
            btnTasi.Name = "btnTasi";
            btnTasi.Size = new Size(98, 28);
            btnTasi.TabIndex = 2;
            btnTasi.Text = "Taşı";
            //
            // btnVazgec
            //
            btnVazgec.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnVazgec.DialogResult = DialogResult.Cancel;
            btnVazgec.Location = new Point(308, 240);
            btnVazgec.Name = "btnVazgec";
            btnVazgec.Size = new Size(98, 28);
            btnVazgec.TabIndex = 3;
            btnVazgec.Text = "Vazgeç";
            //
            // MasaSecForm
            //
            AcceptButton = btnTasi;
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnVazgec;
            ClientSize = new Size(420, 280);
            Controls.Add(btnVazgec);
            Controls.Add(btnTasi);
            Controls.Add(listMasalar);
            Controls.Add(lblBilgi);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(360, 240);
            Name = "MasaSecForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Masa Değiştir";
            ((System.ComponentModel.ISupportInitialize)listMasalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblBilgi;
        private DevExpress.XtraEditors.ImageListBoxControl listMasalar;
        private DevExpress.XtraEditors.SimpleButton btnTasi;
        private DevExpress.XtraEditors.SimpleButton btnVazgec;
    }
}
