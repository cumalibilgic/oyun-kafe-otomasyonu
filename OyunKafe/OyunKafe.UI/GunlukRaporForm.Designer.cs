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
            btnGetir = new DevExpress.XtraEditors.SimpleButton();
            dateGun = new DevExpress.XtraEditors.DateEdit();
            lblTarih = new DevExpress.XtraEditors.LabelControl();
            gridRapor = new DevExpress.XtraGrid.GridControl();
            gridViewRapor = new DevExpress.XtraGrid.Views.Grid.GridView();
            chartGelir = new DevExpress.XtraCharts.ChartControl();
            ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dateGun.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dateGun.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewRapor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartGelir).BeginInit();
            SuspendLayout();
            //
            // pnlUst
            //
            pnlUst.Controls.Add(lblOzet);
            pnlUst.Controls.Add(btnExcel);
            pnlUst.Controls.Add(btnGetir);
            pnlUst.Controls.Add(dateGun);
            pnlUst.Controls.Add(lblTarih);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(1000, 52);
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
            btnExcel.Size = new Size(120, 28);
            btnExcel.TabIndex = 3;
            btnExcel.Text = "Excel'e Aktar";
            btnExcel.Click += btnExcel_Click;
            //
            // lblOzet
            //
            lblOzet.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOzet.Appearance.Options.UseFont = true;
            lblOzet.Location = new Point(440, 17);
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
            gridRapor.Size = new Size(1000, 338);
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
            chartGelir.Size = new Size(1000, 250);
            chartGelir.TabIndex = 2;
            //
            // GunlukRaporForm
            //
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 640);
            Controls.Add(gridRapor);
            Controls.Add(chartGelir);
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
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblTarih;
        private DevExpress.XtraEditors.DateEdit dateGun;
        private DevExpress.XtraEditors.SimpleButton btnGetir;
        private DevExpress.XtraEditors.SimpleButton btnExcel;
        private DevExpress.XtraEditors.LabelControl lblOzet;
        private DevExpress.XtraGrid.GridControl gridRapor;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewRapor;
        private DevExpress.XtraCharts.ChartControl chartGelir;
    }
}
