namespace OyunKafe.UI
{
    partial class RezervasyonlarForm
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
            lblMasa = new DevExpress.XtraEditors.LabelControl();
            lookMasa = new DevExpress.XtraEditors.LookUpEdit();
            lblMusteri = new DevExpress.XtraEditors.LabelControl();
            lookMusteri = new DevExpress.XtraEditors.LookUpEdit();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            dateTarih = new DevExpress.XtraEditors.DateEdit();
            lblSaat = new DevExpress.XtraEditors.LabelControl();
            timeSaat = new DevExpress.XtraEditors.TimeEdit();
            lblSure = new DevExpress.XtraEditors.LabelControl();
            spinSure = new DevExpress.XtraEditors.SpinEdit();
            ((System.ComponentModel.ISupportInitialize)pnlDetay).BeginInit();
            pnlDetay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)lookMasa.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lookMusteri.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateTarih.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)timeSaat.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spinSure.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateTarih.Properties.CalendarTimeProperties).BeginInit();
            SuspendLayout();
            //
            // pnlDetay
            //
            pnlDetay.Controls.Add(spinSure);
            pnlDetay.Controls.Add(lblSure);
            pnlDetay.Controls.Add(timeSaat);
            pnlDetay.Controls.Add(lblSaat);
            pnlDetay.Controls.Add(dateTarih);
            pnlDetay.Controls.Add(lblTarih);
            pnlDetay.Controls.Add(lookMusteri);
            pnlDetay.Controls.Add(lblMusteri);
            pnlDetay.Controls.Add(lookMasa);
            pnlDetay.Controls.Add(lblMasa);
            pnlDetay.Text = "Rezervasyon Bilgileri";
            //
            // lblMasa
            //
            lblMasa.Location = new Point(16, 44);
            lblMasa.Name = "lblMasa";
            lblMasa.Size = new Size(70, 13);
            lblMasa.TabIndex = 0;
            lblMasa.Text = "Masa:";
            //
            // lookMasa
            //
            lookMasa.Location = new Point(124, 40);
            lookMasa.Name = "lookMasa";
            lookMasa.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lookMasa.Properties.NullText = "Masa seçin";
            lookMasa.Size = new Size(196, 20);
            lookMasa.TabIndex = 1;
            //
            // lblMusteri
            //
            lblMusteri.Location = new Point(16, 76);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Size = new Size(70, 13);
            lblMusteri.TabIndex = 2;
            lblMusteri.Text = "Müşteri:";
            //
            // lookMusteri
            //
            lookMusteri.Location = new Point(124, 72);
            lookMusteri.Name = "lookMusteri";
            lookMusteri.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lookMusteri.Properties.NullText = "Müşteri seçin";
            lookMusteri.Size = new Size(196, 20);
            lookMusteri.TabIndex = 3;
            //
            // lblTarih
            //
            lblTarih.Location = new Point(16, 108);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(70, 13);
            lblTarih.TabIndex = 4;
            lblTarih.Text = "Tarih:";
            //
            // dateTarih
            //
            dateTarih.Location = new Point(124, 104);
            dateTarih.Name = "dateTarih";
            dateTarih.EditValue = null;
            dateTarih.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateTarih.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateTarih.Size = new Size(130, 20);
            dateTarih.TabIndex = 5;
            //
            // lblSaat
            //
            lblSaat.Location = new Point(16, 140);
            lblSaat.Name = "lblSaat";
            lblSaat.Size = new Size(70, 13);
            lblSaat.TabIndex = 6;
            lblSaat.Text = "Saat:";
            //
            // timeSaat
            //
            timeSaat.Location = new Point(124, 136);
            timeSaat.Name = "timeSaat";
            timeSaat.EditValue = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            timeSaat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            timeSaat.Properties.DisplayFormat.FormatString = "HH:mm";
            timeSaat.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            timeSaat.Properties.EditFormat.FormatString = "HH:mm";
            timeSaat.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            timeSaat.Properties.MaskSettings.Set("mask", "HH:mm");
            timeSaat.Size = new Size(130, 20);
            timeSaat.TabIndex = 7;
            //
            // lblSure
            //
            lblSure.Location = new Point(16, 172);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(70, 13);
            lblSure.TabIndex = 8;
            lblSure.Text = "Süre (dakika):";
            //
            // spinSure
            //
            spinSure.Location = new Point(124, 168);
            spinSure.Name = "spinSure";
            spinSure.EditValue = new decimal(new int[] { 60, 0, 0, 0 });
            spinSure.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spinSure.Properties.Increment = new decimal(new int[] { 30, 0, 0, 0 });
            spinSure.Properties.IsFloatValue = false;
            spinSure.Properties.MaskSettings.Set("mask", "N00");
            spinSure.Properties.MaxValue = new decimal(new int[] { 480, 0, 0, 0 });
            spinSure.Properties.MinValue = new decimal(new int[] { 30, 0, 0, 0 });
            spinSure.Size = new Size(130, 20);
            spinSure.TabIndex = 9;
            //
            // RezervasyonlarForm
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 461);
            Name = "RezervasyonlarForm";
            Text = "Rezervasyonlar";
            ((System.ComponentModel.ISupportInitialize)pnlDetay).EndInit();
            pnlDetay.ResumeLayout(false);
            pnlDetay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dateTarih.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lookMasa.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lookMusteri.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateTarih.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)timeSaat.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spinSure.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblMasa;
        private DevExpress.XtraEditors.LookUpEdit lookMasa;
        private DevExpress.XtraEditors.LabelControl lblMusteri;
        private DevExpress.XtraEditors.LookUpEdit lookMusteri;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.DateEdit dateTarih;
        private DevExpress.XtraEditors.LabelControl lblSaat;
        private DevExpress.XtraEditors.TimeEdit timeSaat;
        private DevExpress.XtraEditors.LabelControl lblSure;
        private DevExpress.XtraEditors.SpinEdit spinSure;
    }
}
