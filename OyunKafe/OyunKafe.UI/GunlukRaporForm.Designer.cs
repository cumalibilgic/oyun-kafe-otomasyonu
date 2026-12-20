namespace OyunKafe.UI
{
    partial class GunlukRaporForm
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
            pnlUst = new DevExpress.XtraEditors.PanelControl();
            lblOzet = new DevExpress.XtraEditors.LabelControl();
            btnExcel = new DevExpress.XtraEditors.SimpleButton();
            btnPdf = new DevExpress.XtraEditors.SimpleButton();
            btnGetir = new DevExpress.XtraEditors.SimpleButton();
            dateGun = new DevExpress.XtraEditors.DateEdit();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            gridRapor = new DevExpress.XtraGrid.GridControl();
            gridViewRapor = new DevExpress.XtraGrid.Views.Grid.GridView();
            chartGelir = new DevExpress.XtraCharts.ChartControl();
            grpAsistan = new DevExpress.XtraEditors.GroupControl();
            lblAsistanBilgi = new DevExpress.XtraEditors.LabelControl();
            btnOzetle = new DevExpress.XtraEditors.SimpleButton();
            lblSoru = new DevExpress.XtraEditors.LabelControl();
            memoSoru = new DevExpress.XtraEditors.MemoEdit();
            btnSor = new DevExpress.XtraEditors.SimpleButton();
            memoYanit = new DevExpress.XtraEditors.MemoEdit();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dateGun.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateGun.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartGelir).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpAsistan).BeginInit();
            grpAsistan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)memoSoru.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoYanit.Properties).BeginInit();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(lblOzet);
            pnlUst.Controls.Add(btnPdf);
            pnlUst.Controls.Add(btnExcel);
            pnlUst.Controls.Add(btnGetir);
            pnlUst.Controls.Add(dateGun);
            pnlUst.Controls.Add(lblTarih);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1300, 52);
            pnlUst.TabIndex = 0;
            //
            // lblTarih
            //
            lblTarih.Location = new Point(14, 19);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(27, 13);
            lblTarih.TabIndex = 0;
            lblTarih.Text = "Tarih:";
            //
            // dateGun
            //
            dateGun.EditValue = null;
            dateGun.Location = new Point(56, 15);
            dateGun.Name = "dateGun";
            dateGun.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateGun.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dateGun.Size = new Size(130, 20);
            dateGun.TabIndex = 1;
            //
            // btnGetir
            //
            btnGetir.Location = new Point(196, 12);
            btnGetir.Name = "btnGetir";
            btnGetir.Size = new Size(100, 28);
            btnGetir.TabIndex = 2;
            btnGetir.Text = "Raporu Getir";
            btnGetir.Click += btnGetir_Click;
            //
            // btnExcel
            //
            btnExcel.Location = new Point(302, 12);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(66, 28);
            btnExcel.TabIndex = 3;
            btnExcel.Text = "Excel";
            btnExcel.Click += btnExcel_Click;
            //
            // btnPdf
            //
            btnPdf.Location = new Point(372, 12);
            btnPdf.Name = "btnPdf";
            btnPdf.Size = new Size(58, 28);
            btnPdf.TabIndex = 5;
            btnPdf.Text = "PDF";
            btnPdf.Click += btnPdf_Click;
            //
            // lblOzet
            //
            lblOzet.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOzet.Appearance.Options.UseFont = true;
            lblOzet.Location = new Point(440, 8);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(9, 17);
            lblOzet.TabIndex = 4;
            lblOzet.Text = "-";
            //
            // gridRapor
            //
            gridRapor.Dock = DockStyle.Fill;
            gridRapor.Location = new Point(0, 52);
            gridRapor.MainView = gridViewRapor;
            gridRapor.Name = "gridRapor";
            gridRapor.Size = new Size(920, 338);
            gridRapor.TabIndex = 1;
            gridRapor.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewRapor });
            //
            // gridViewRapor
            //
            gridViewRapor.GridControl = gridRapor;
            gridViewRapor.Name = "gridViewRapor";
            gridViewRapor.OptionsBehavior.Editable = false;
            gridViewRapor.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridViewRapor.OptionsView.ShowFooter = true;
            gridViewRapor.OptionsView.ShowGroupPanel = false;
            //
            // chartGelir
            //
            chartGelir.Dock = DockStyle.Bottom;
            chartGelir.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chartGelir.Location = new Point(0, 390);
            chartGelir.Name = "chartGelir";
            chartGelir.Size = new Size(920, 250);
            chartGelir.TabIndex = 2;
            //
            // grpAsistan
            //
            grpAsistan.Controls.Add(memoYanit);
            grpAsistan.Controls.Add(btnSor);
            grpAsistan.Controls.Add(memoSoru);
            grpAsistan.Controls.Add(lblSoru);
            grpAsistan.Controls.Add(btnOzetle);
            grpAsistan.Controls.Add(lblAsistanBilgi);
            grpAsistan.Dock = DockStyle.Right;
            grpAsistan.Location = new Point(920, 52);
            grpAsistan.Name = "grpAsistan";
            grpAsistan.Size = new Size(380, 588);
            grpAsistan.TabIndex = 3;
            grpAsistan.Text = "Yapay Zeka Asistanı";
            //
            // lblAsistanBilgi
            //
            lblAsistanBilgi.Appearance.ForeColor = Color.DimGray;
            lblAsistanBilgi.Appearance.Options.UseForeColor = true;
            lblAsistanBilgi.Location = new Point(14, 34);
            lblAsistanBilgi.Name = "lblAsistanBilgi";
            lblAsistanBilgi.Size = new Size(200, 13);
            lblAsistanBilgi.TabIndex = 0;
            lblAsistanBilgi.Text = "Seçilen günün verileri yapay zekaya gönderilir.";
            //
            // btnOzetle
            //
            btnOzetle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnOzetle.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOzetle.Appearance.Options.UseFont = true;
            btnOzetle.Location = new Point(14, 58);
            btnOzetle.Name = "btnOzetle";
            btnOzetle.Size = new Size(352, 34);
            btnOzetle.TabIndex = 1;
            btnOzetle.Text = "Günü Özetle ve Öneri Ver";
            btnOzetle.Click += btnOzetle_Click;
            //
            // lblSoru
            //
            lblSoru.Location = new Point(14, 106);
            lblSoru.Name = "lblSoru";
            lblSoru.Size = new Size(160, 13);
            lblSoru.TabIndex = 2;
            lblSoru.Text = "Ya da kendi sorunuzu yazın:";
            //
            // memoSoru
            //
            memoSoru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            memoSoru.Location = new Point(14, 124);
            memoSoru.Name = "memoSoru";
            memoSoru.Properties.MaxLength = 500;
            memoSoru.Properties.NullValuePrompt = "Örn: Hangi ürünün stoğunu artırmalıyım?";
            memoSoru.Size = new Size(352, 54);
            memoSoru.TabIndex = 3;
            //
            // btnSor
            //
            btnSor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSor.Location = new Point(246, 184);
            btnSor.Name = "btnSor";
            btnSor.Size = new Size(120, 28);
            btnSor.TabIndex = 4;
            btnSor.Text = "Soruyu Gönder";
            btnSor.Click += btnSor_Click;
            //
            // memoYanit
            //
            memoYanit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            memoYanit.Location = new Point(14, 222);
            memoYanit.Name = "memoYanit";
            memoYanit.Properties.ReadOnly = true;
            memoYanit.Properties.ScrollBars = ScrollBars.Vertical;
            memoYanit.Properties.NullValuePrompt = "Yapay zeka yanıtı burada görünecek.";
            memoYanit.Size = new Size(352, 352);
            memoYanit.TabIndex = 5;
            //
            // GunlukRaporForm
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1300, 640);
            Controls.Add(gridRapor);
            Controls.Add(chartGelir);
            Controls.Add(grpAsistan);
            Controls.Add(pnlUst);
            MinimizeBox = false;
            Name = "GunlukRaporForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Günlük Rapor";
            Load += GunlukRaporForm_Load;
            ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dateGun.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dateGun.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridRapor).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewRapor).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartGelir).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpAsistan).EndInit();
            grpAsistan.ResumeLayout(false);
            grpAsistan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)memoSoru.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoYanit.Properties).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.DateEdit dateGun;
        private DevExpress.XtraEditors.SimpleButton btnGetir;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.SimpleButton btnPdf;
        private DevExpress.XtraEditors.LabelControl lblOzet;
        private DevExpress.XtraGrid.GridControl gridRapor;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewRapor;
        private DevExpress.XtraCharts.ChartControl chartGelir;
        private DevExpress.XtraEditors.GroupControl grpAsistan;
        private DevExpress.XtraEditors.LabelControl lblAsistanBilgi;
        private DevExpress.XtraEditors.SimpleButton btnOzetle;
        private DevExpress.XtraEditors.LabelControl lblSoru;
        private DevExpress.XtraEditors.MemoEdit memoSoru;
        private DevExpress.XtraEditors.SimpleButton btnSor;
        private DevExpress.XtraEditors.MemoEdit memoYanit;
    }
}
