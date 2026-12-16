namespace QLKhachSan.GUI
{
    partial class frmBaoCaoHoaDon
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
            rpvHoaDon = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // rpvHoaDon
            rpvHoaDon.Name = "rpvHoaDon";
            rpvHoaDon.Dock = DockStyle.Fill;
            rpvHoaDon.Location = new Point(0, 0);
            rpvHoaDon.Size = new Size(900, 700);
            rpvHoaDon.TabIndex = 0;
            // frmBaoCaoHoaDon
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 700);
            Controls.Add(rpvHoaDon);
            Name = "frmBaoCaoHoaDon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Báo cáo hóa đơn";
            Load += frmBaoCaoHoaDon_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer rpvHoaDon;
    }
}
