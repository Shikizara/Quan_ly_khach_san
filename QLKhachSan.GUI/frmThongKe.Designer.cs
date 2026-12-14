namespace QLKhachSan.GUI
{
    partial class frmThongKe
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
            lblTu = new Label();
            dtpTu = new DateTimePicker();
            lblDen = new Label();
            dtpDen = new DateTimePicker();
            btnXem = new Button();
            btnXuatExcel = new Button();
            grpTongQuan = new GroupBox();
            lblSoHD = new Label();
            lblDoanhThu = new Label();
            lblDTPhong = new Label();
            lblDTDichVu = new Label();
            lblSoKhach = new Label();
            tabThongKe = new TabControl();
            tabDoanhThu = new TabPage();
            lblNam = new Label();
            nudNam = new NumericUpDown();
            btnXemNam = new Button();
            bieuDo = new BieuDoCot();
            dgvDoanhThu = new DataGridView();
            tabDichVu = new TabPage();
            dgvDichVu = new DataGridView();
            tabKhachHang = new TabPage();
            dgvKhachHang = new DataGridView();
            tabCongSuat = new TabPage();
            lblThang = new Label();
            nudThang = new NumericUpDown();
            lblNamCS = new Label();
            nudNamCS = new NumericUpDown();
            btnXemCongSuat = new Button();
            dgvCongSuat = new DataGridView();
            tabLoaiPhong = new TabPage();
            dgvLoaiPhong = new DataGridView();
            tabHoaDonTop = new TabPage();
            dgvHoaDonTop = new DataGridView();
            grpTongQuan.SuspendLayout();
            tabThongKe.SuspendLayout();
            tabDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudNam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
            tabDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            tabKhachHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            tabCongSuat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNamCS).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCongSuat).BeginInit();
            tabLoaiPhong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).BeginInit();
            tabHoaDonTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonTop).BeginInit();
            SuspendLayout();
            // lblTu
            lblTu.Name = "lblTu";
            lblTu.Location = new Point(12, 16);
            lblTu.AutoSize = true;
            lblTu.Text = "Từ ngày:";
            // dtpTu
            dtpTu.Name = "dtpTu";
            dtpTu.Location = new Point(80, 12);
            dtpTu.Size = new Size(140, 27);
            dtpTu.TabIndex = 0;
            dtpTu.Format = DateTimePickerFormat.Custom;
            dtpTu.CustomFormat = "dd/MM/yyyy";
            // lblDen
            lblDen.Name = "lblDen";
            lblDen.Location = new Point(235, 16);
            lblDen.AutoSize = true;
            lblDen.Text = "Đến ngày:";
            // dtpDen
            dtpDen.Name = "dtpDen";
            dtpDen.Location = new Point(310, 12);
            dtpDen.Size = new Size(140, 27);
            dtpDen.TabIndex = 1;
            dtpDen.Format = DateTimePickerFormat.Custom;
            dtpDen.CustomFormat = "dd/MM/yyyy";
            // btnXem
            btnXem.Name = "btnXem";
            btnXem.Location = new Point(465, 11);
            btnXem.Size = new Size(130, 30);
            btnXem.Text = "Xem thống kê";
            btnXem.TabIndex = 2;
            btnXem.UseVisualStyleBackColor = true;
            btnXem.Click += btnXem_Click;
            // btnXuatExcel
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Location = new Point(605, 11);
            btnXuatExcel.Size = new Size(220, 30);
            btnXuatExcel.Text = "Xuất Excel (tab đang xem)";
            btnXuatExcel.TabIndex = 3;
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // grpTongQuan
            grpTongQuan.Name = "grpTongQuan";
            grpTongQuan.Location = new Point(12, 50);
            grpTongQuan.Size = new Size(1064, 64);
            grpTongQuan.Text = "Tổng quan trong khoảng ngày";
            grpTongQuan.TabIndex = 4;
            // lblSoHD
            lblSoHD.Name = "lblSoHD";
            lblSoHD.Location = new Point(16, 28);
            lblSoHD.AutoSize = true;
            lblSoHD.Text = "Số hóa đơn: 0";
            lblSoHD.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpTongQuan.Controls.Add(lblSoHD);
            // lblDoanhThu
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Location = new Point(190, 28);
            lblDoanhThu.AutoSize = true;
            lblDoanhThu.Text = "Doanh thu: 0 ₫";
            lblDoanhThu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpTongQuan.Controls.Add(lblDoanhThu);
            // lblDTPhong
            lblDTPhong.Name = "lblDTPhong";
            lblDTPhong.Location = new Point(450, 28);
            lblDTPhong.AutoSize = true;
            lblDTPhong.Text = "Tiền phòng: 0 ₫";
            grpTongQuan.Controls.Add(lblDTPhong);
            // lblDTDichVu
            lblDTDichVu.Name = "lblDTDichVu";
            lblDTDichVu.Location = new Point(700, 28);
            lblDTDichVu.AutoSize = true;
            lblDTDichVu.Text = "Tiền dịch vụ: 0 ₫";
            grpTongQuan.Controls.Add(lblDTDichVu);
            // lblSoKhach
            lblSoKhach.Name = "lblSoKhach";
            lblSoKhach.Location = new Point(930, 28);
            lblSoKhach.AutoSize = true;
            lblSoKhach.Text = "Số khách: 0";
            grpTongQuan.Controls.Add(lblSoKhach);
            // tabThongKe
            tabThongKe.Name = "tabThongKe";
            tabThongKe.Location = new Point(12, 124);
            tabThongKe.Size = new Size(1064, 556);
            tabThongKe.TabIndex = 5;
            // tabDoanhThu
            tabDoanhThu.Name = "tabDoanhThu";
            tabDoanhThu.Text = "Doanh thu theo tháng";
            tabDoanhThu.TabIndex = 6;
            tabThongKe.Controls.Add(tabDoanhThu);
            // lblNam
            lblNam.Name = "lblNam";
            lblNam.Location = new Point(12, 14);
            lblNam.AutoSize = true;
            lblNam.Text = "Năm:";
            tabDoanhThu.Controls.Add(lblNam);
            // nudNam
            nudNam.Name = "nudNam";
            nudNam.Location = new Point(60, 10);
            nudNam.Size = new Size(90, 27);
            nudNam.TabIndex = 7;
            nudNam.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            nudNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            tabDoanhThu.Controls.Add(nudNam);
            // btnXemNam
            btnXemNam.Name = "btnXemNam";
            btnXemNam.Location = new Point(160, 9);
            btnXemNam.Size = new Size(80, 30);
            btnXemNam.Text = "Xem";
            btnXemNam.TabIndex = 8;
            btnXemNam.UseVisualStyleBackColor = true;
            btnXemNam.Click += btnXemNam_Click;
            tabDoanhThu.Controls.Add(btnXemNam);
            // bieuDo
            bieuDo.Name = "bieuDo";
            bieuDo.Location = new Point(12, 48);
            bieuDo.Size = new Size(640, 460);
            bieuDo.TabIndex = 9;
            bieuDo.BorderStyle = BorderStyle.FixedSingle;
            tabDoanhThu.Controls.Add(bieuDo);
            // dgvDoanhThu
            dgvDoanhThu.Name = "dgvDoanhThu";
            dgvDoanhThu.Location = new Point(664, 48);
            dgvDoanhThu.Size = new Size(376, 460);
            dgvDoanhThu.TabIndex = 10;
            dgvDoanhThu.AllowUserToAddRows = false;
            dgvDoanhThu.AllowUserToDeleteRows = false;
            dgvDoanhThu.ReadOnly = true;
            dgvDoanhThu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThu.RowHeadersVisible = false;
            dgvDoanhThu.BackgroundColor = SystemColors.Window;
            tabDoanhThu.Controls.Add(dgvDoanhThu);
            // tabDichVu
            tabDichVu.Name = "tabDichVu";
            tabDichVu.Text = "Dịch vụ dùng nhiều";
            tabDichVu.TabIndex = 11;
            tabThongKe.Controls.Add(tabDichVu);
            // dgvDichVu
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.Location = new Point(12, 12);
            dgvDichVu.Size = new Size(1028, 470);
            dgvDichVu.TabIndex = 12;
            dgvDichVu.AllowUserToAddRows = false;
            dgvDichVu.AllowUserToDeleteRows = false;
            dgvDichVu.ReadOnly = true;
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDichVu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDichVu.RowHeadersVisible = false;
            dgvDichVu.BackgroundColor = SystemColors.Window;
            tabDichVu.Controls.Add(dgvDichVu);
            // tabKhachHang
            tabKhachHang.Name = "tabKhachHang";
            tabKhachHang.Text = "Khách chi tiêu nhiều";
            tabKhachHang.TabIndex = 13;
            tabThongKe.Controls.Add(tabKhachHang);
            // dgvKhachHang
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.Location = new Point(12, 12);
            dgvKhachHang.Size = new Size(1028, 470);
            dgvKhachHang.TabIndex = 14;
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.BackgroundColor = SystemColors.Window;
            tabKhachHang.Controls.Add(dgvKhachHang);
            // tabCongSuat
            tabCongSuat.Name = "tabCongSuat";
            tabCongSuat.Text = "Công suất phòng";
            tabCongSuat.TabIndex = 15;
            tabThongKe.Controls.Add(tabCongSuat);
            // lblThang
            lblThang.Name = "lblThang";
            lblThang.Location = new Point(12, 14);
            lblThang.AutoSize = true;
            lblThang.Text = "Tháng:";
            tabCongSuat.Controls.Add(lblThang);
            // nudThang
            nudThang.Name = "nudThang";
            nudThang.Location = new Point(70, 10);
            nudThang.Size = new Size(60, 27);
            nudThang.TabIndex = 16;
            nudThang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudThang.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            nudThang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            tabCongSuat.Controls.Add(nudThang);
            // lblNamCS
            lblNamCS.Name = "lblNamCS";
            lblNamCS.Location = new Point(150, 14);
            lblNamCS.AutoSize = true;
            lblNamCS.Text = "Năm:";
            tabCongSuat.Controls.Add(lblNamCS);
            // nudNamCS
            nudNamCS.Name = "nudNamCS";
            nudNamCS.Location = new Point(200, 10);
            nudNamCS.Size = new Size(90, 27);
            nudNamCS.TabIndex = 17;
            nudNamCS.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            nudNamCS.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudNamCS.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            tabCongSuat.Controls.Add(nudNamCS);
            // btnXemCongSuat
            btnXemCongSuat.Name = "btnXemCongSuat";
            btnXemCongSuat.Location = new Point(300, 9);
            btnXemCongSuat.Size = new Size(80, 30);
            btnXemCongSuat.Text = "Xem";
            btnXemCongSuat.TabIndex = 18;
            btnXemCongSuat.UseVisualStyleBackColor = true;
            btnXemCongSuat.Click += btnXemCongSuat_Click;
            tabCongSuat.Controls.Add(btnXemCongSuat);
            // dgvCongSuat
            dgvCongSuat.Name = "dgvCongSuat";
            dgvCongSuat.Location = new Point(12, 48);
            dgvCongSuat.Size = new Size(1028, 460);
            dgvCongSuat.TabIndex = 19;
            dgvCongSuat.AllowUserToAddRows = false;
            dgvCongSuat.AllowUserToDeleteRows = false;
            dgvCongSuat.ReadOnly = true;
            dgvCongSuat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCongSuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCongSuat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCongSuat.RowHeadersVisible = false;
            dgvCongSuat.BackgroundColor = SystemColors.Window;
            tabCongSuat.Controls.Add(dgvCongSuat);
            // tabLoaiPhong
            tabLoaiPhong.Name = "tabLoaiPhong";
            tabLoaiPhong.Text = "Loại phòng đặt nhiều";
            tabLoaiPhong.TabIndex = 20;
            tabThongKe.Controls.Add(tabLoaiPhong);
            // dgvLoaiPhong
            dgvLoaiPhong.Name = "dgvLoaiPhong";
            dgvLoaiPhong.Location = new Point(12, 12);
            dgvLoaiPhong.Size = new Size(1028, 470);
            dgvLoaiPhong.TabIndex = 21;
            dgvLoaiPhong.AllowUserToAddRows = false;
            dgvLoaiPhong.AllowUserToDeleteRows = false;
            dgvLoaiPhong.ReadOnly = true;
            dgvLoaiPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoaiPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLoaiPhong.RowHeadersVisible = false;
            dgvLoaiPhong.BackgroundColor = SystemColors.Window;
            tabLoaiPhong.Controls.Add(dgvLoaiPhong);
            // tabHoaDonTop
            tabHoaDonTop.Name = "tabHoaDonTop";
            tabHoaDonTop.Text = "Hóa đơn cao nhất";
            tabHoaDonTop.TabIndex = 22;
            tabThongKe.Controls.Add(tabHoaDonTop);
            // dgvHoaDonTop
            dgvHoaDonTop.Name = "dgvHoaDonTop";
            dgvHoaDonTop.Location = new Point(12, 12);
            dgvHoaDonTop.Size = new Size(1028, 470);
            dgvHoaDonTop.TabIndex = 23;
            dgvHoaDonTop.AllowUserToAddRows = false;
            dgvHoaDonTop.AllowUserToDeleteRows = false;
            dgvHoaDonTop.ReadOnly = true;
            dgvHoaDonTop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonTop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonTop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonTop.RowHeadersVisible = false;
            dgvHoaDonTop.BackgroundColor = SystemColors.Window;
            tabHoaDonTop.Controls.Add(dgvHoaDonTop);
            // frmThongKe
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1090, 690);
            Controls.Add(tabThongKe);
            Controls.Add(grpTongQuan);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnXem);
            Controls.Add(dtpDen);
            Controls.Add(lblDen);
            Controls.Add(dtpTu);
            Controls.Add(lblTu);
            Name = "frmThongKe";
            Text = "Thống kê - Báo cáo";
            Load += frmThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonTop).EndInit();
            tabHoaDonTop.ResumeLayout(false);
            tabHoaDonTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).EndInit();
            tabLoaiPhong.ResumeLayout(false);
            tabLoaiPhong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCongSuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNamCS).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudThang).EndInit();
            tabCongSuat.ResumeLayout(false);
            tabCongSuat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            tabKhachHang.ResumeLayout(false);
            tabKhachHang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            tabDichVu.ResumeLayout(false);
            tabDichVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNam).EndInit();
            tabDoanhThu.ResumeLayout(false);
            tabDoanhThu.PerformLayout();
            tabThongKe.ResumeLayout(false);
            tabThongKe.PerformLayout();
            grpTongQuan.ResumeLayout(false);
            grpTongQuan.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTu;
        private DateTimePicker dtpTu;
        private Label lblDen;
        private DateTimePicker dtpDen;
        private Button btnXem;
        private Button btnXuatExcel;
        private GroupBox grpTongQuan;
        private Label lblSoHD;
        private Label lblDoanhThu;
        private Label lblDTPhong;
        private Label lblDTDichVu;
        private Label lblSoKhach;
        private TabControl tabThongKe;
        private TabPage tabDoanhThu;
        private Label lblNam;
        private NumericUpDown nudNam;
        private Button btnXemNam;
        private BieuDoCot bieuDo;
        private DataGridView dgvDoanhThu;
        private TabPage tabDichVu;
        private DataGridView dgvDichVu;
        private TabPage tabKhachHang;
        private DataGridView dgvKhachHang;
        private TabPage tabCongSuat;
        private Label lblThang;
        private NumericUpDown nudThang;
        private Label lblNamCS;
        private NumericUpDown nudNamCS;
        private Button btnXemCongSuat;
        private DataGridView dgvCongSuat;
        private TabPage tabLoaiPhong;
        private DataGridView dgvLoaiPhong;
        private TabPage tabHoaDonTop;
        private DataGridView dgvHoaDonTop;
    }
}