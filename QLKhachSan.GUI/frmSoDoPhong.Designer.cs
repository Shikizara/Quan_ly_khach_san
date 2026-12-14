namespace QLKhachSan.GUI
{
    partial class frmSoDoPhong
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
            components = new System.ComponentModel.Container();
            pnlTren = new Panel();
            flpChuThich = new FlowLayoutPanel();
            btnLamMoi = new Button();
            lblTongQuan = new Label();
            flpSoDo = new FlowLayoutPanel();
            mnuPhong = new ContextMenuStrip(components);
            mnuXemThongTin = new ToolStripMenuItem();
            mnuDonXong = new ToolStripMenuItem();
            mnuBaoTri = new ToolStripMenuItem();
            pnlTren.SuspendLayout();
            mnuPhong.SuspendLayout();
            SuspendLayout();
            // pnlTren
            pnlTren.Controls.Add(flpChuThich);
            pnlTren.Controls.Add(btnLamMoi);
            pnlTren.Controls.Add(lblTongQuan);
            pnlTren.Dock = DockStyle.Top;
            pnlTren.Location = new Point(0, 0);
            pnlTren.Name = "pnlTren";
            pnlTren.Size = new Size(984, 80);
            pnlTren.TabIndex = 0;
            // flpChuThich
            flpChuThich.Location = new Point(12, 8);
            flpChuThich.Name = "flpChuThich";
            flpChuThich.Size = new Size(700, 32);
            flpChuThich.TabIndex = 0;
            // btnLamMoi
            btnLamMoi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoi.Location = new Point(872, 8);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(100, 32);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // lblTongQuan
            lblTongQuan.AutoSize = true;
            lblTongQuan.Location = new Point(12, 50);
            lblTongQuan.Name = "lblTongQuan";
            lblTongQuan.Text = "Tổng quan";
            // flpSoDo
            flpSoDo.AutoScroll = true;
            flpSoDo.Dock = DockStyle.Fill;
            flpSoDo.Location = new Point(0, 80);
            flpSoDo.Name = "flpSoDo";
            flpSoDo.Padding = new Padding(8);
            flpSoDo.Size = new Size(984, 570);
            flpSoDo.TabIndex = 1;
            // mnuPhong
            mnuPhong.ImageScalingSize = new Size(20, 20);
            mnuPhong.Items.AddRange(new ToolStripItem[] { mnuXemThongTin, mnuDonXong, mnuBaoTri });
            mnuPhong.Name = "mnuPhong";
            mnuXemThongTin.Name = "mnuXemThongTin";
            mnuXemThongTin.Text = "Xem thông tin";
            mnuXemThongTin.Click += mnuXemThongTin_Click;
            mnuDonXong.Name = "mnuDonXong";
            mnuDonXong.Text = "Đã dọn xong (chuyển sang Trống)";
            mnuDonXong.Click += mnuDonXong_Click;
            mnuBaoTri.Name = "mnuBaoTri";
            mnuBaoTri.Text = "Chuyển sang Bảo trì";
            mnuBaoTri.Click += mnuBaoTri_Click;
            // frmSoDoPhong
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 650);
            Controls.Add(flpSoDo);
            Controls.Add(pnlTren);
            Name = "frmSoDoPhong";
            Text = "Sơ đồ phòng";
            Load += frmSoDoPhong_Load;
            pnlTren.ResumeLayout(false);
            pnlTren.PerformLayout();
            mnuPhong.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTren;
        private FlowLayoutPanel flpChuThich;
        private Button btnLamMoi;
        private Label lblTongQuan;
        private FlowLayoutPanel flpSoDo;
        private ContextMenuStrip mnuPhong;
        private ToolStripMenuItem mnuXemThongTin;
        private ToolStripMenuItem mnuDonXong;
        private ToolStripMenuItem mnuBaoTri;
    }
}