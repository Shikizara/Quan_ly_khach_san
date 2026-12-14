namespace QLKhachSan.GUI
{
    partial class frmMain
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
            menuChinh = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuDanhMuc = new ToolStripMenuItem();
            mnuLoaiPhong = new ToolStripMenuItem();
            mnuPhong = new ToolStripMenuItem();
            mnuDichVu = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuTaiKhoan = new ToolStripMenuItem();
            mnuNghiepVu = new ToolStripMenuItem();
            mnuSoDoPhong = new ToolStripMenuItem();
            mnuDatPhong = new ToolStripMenuItem();
            mnuNhanPhong = new ToolStripMenuItem();
            mnuSuDungDichVu = new ToolStripMenuItem();
            mnuTraPhong = new ToolStripMenuItem();
            mnuHoaDon = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            thanhTrangThai = new StatusStrip();
            lblNguoiDung = new ToolStripStatusLabel();
            lblVaiTro = new ToolStripStatusLabel();
            lblKhoangTrong = new ToolStripStatusLabel();
            lblDongHo = new ToolStripStatusLabel();
            timerDongHo = new System.Windows.Forms.Timer(components);
            menuChinh.SuspendLayout();
            thanhTrangThai.SuspendLayout();
            SuspendLayout();
            // menuChinh
            menuChinh.ImageScalingSize = new Size(20, 20);
            menuChinh.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuDanhMuc, mnuNghiepVu, mnuThongKe });
            menuChinh.Location = new Point(0, 0);
            menuChinh.Name = "menuChinh";
            menuChinh.Size = new Size(1100, 28);
            menuChinh.TabIndex = 0;
            // mnuHeThong
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDoiMatKhau, mnuDangXuat, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Text = "Hệ thống";
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // mnuDanhMuc
            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuLoaiPhong, mnuPhong, mnuDichVu, mnuKhachHang, mnuNhanVien, mnuTaiKhoan });
            mnuDanhMuc.Name = "mnuDanhMuc";
            mnuDanhMuc.Text = "Danh mục";
            mnuLoaiPhong.Name = "mnuLoaiPhong";
            mnuLoaiPhong.Text = "Loại phòng";
            mnuLoaiPhong.Click += mnuLoaiPhong_Click;
            mnuPhong.Name = "mnuPhong";
            mnuPhong.Text = "Phòng";
            mnuPhong.Click += mnuPhong_Click;
            mnuDichVu.Name = "mnuDichVu";
            mnuDichVu.Text = "Dịch vụ";
            mnuDichVu.Click += mnuDichVu_Click;
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Text = "Khách hàng";
            mnuKhachHang.Click += mnuKhachHang_Click;
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Text = "Nhân viên";
            mnuNhanVien.Click += mnuNhanVien_Click;
            mnuTaiKhoan.Name = "mnuTaiKhoan";
            mnuTaiKhoan.Text = "Tài khoản";
            mnuTaiKhoan.Click += mnuTaiKhoan_Click;
            // mnuNghiepVu
            mnuNghiepVu.DropDownItems.AddRange(new ToolStripItem[] { mnuSoDoPhong, mnuDatPhong, mnuNhanPhong, mnuSuDungDichVu, mnuTraPhong, mnuHoaDon });
            mnuNghiepVu.Name = "mnuNghiepVu";
            mnuNghiepVu.Text = "Nghiệp vụ";
            mnuSoDoPhong.Name = "mnuSoDoPhong";
            mnuSoDoPhong.Text = "Sơ đồ phòng";
            mnuSoDoPhong.Click += mnuSoDoPhong_Click;
            mnuDatPhong.Name = "mnuDatPhong";
            mnuDatPhong.Text = "Đặt phòng";
            mnuDatPhong.Click += mnuDatPhong_Click;
            mnuNhanPhong.Name = "mnuNhanPhong";
            mnuNhanPhong.Text = "Nhận phòng";
            mnuNhanPhong.Click += mnuNhanPhong_Click;
            mnuSuDungDichVu.Name = "mnuSuDungDichVu";
            mnuSuDungDichVu.Text = "Dịch vụ phòng";
            mnuSuDungDichVu.Click += mnuSuDungDichVu_Click;
            mnuTraPhong.Name = "mnuTraPhong";
            mnuTraPhong.Text = "Trả phòng";
            mnuTraPhong.Click += mnuTraPhong_Click;
            mnuHoaDon.Name = "mnuHoaDon";
            mnuHoaDon.Text = "Hóa đơn";
            mnuHoaDon.Click += mnuHoaDon_Click;
            // mnuThongKe
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Text = "Thống kê";
            mnuThongKe.Click += mnuThongKe_Click;
            // thanhTrangThai
            thanhTrangThai.ImageScalingSize = new Size(20, 20);
            thanhTrangThai.Items.AddRange(new ToolStripItem[] { lblNguoiDung, lblVaiTro, lblKhoangTrong, lblDongHo });
            thanhTrangThai.Location = new Point(0, 674);
            thanhTrangThai.Name = "thanhTrangThai";
            thanhTrangThai.Size = new Size(1100, 26);
            thanhTrangThai.TabIndex = 1;
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Text = "Người dùng:";
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Text = "Vai trò:";
            lblKhoangTrong.Name = "lblKhoangTrong";
            lblKhoangTrong.Spring = true;
            lblKhoangTrong.Text = " ";
            lblDongHo.Name = "lblDongHo";
            lblDongHo.Text = "00:00:00";
            // timerDongHo
            timerDongHo.Interval = 1000;
            timerDongHo.Tick += timerDongHo_Tick;
            // frmMain
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(thanhTrangThai);
            Controls.Add(menuChinh);
            IsMdiContainer = true;
            MainMenuStrip = menuChinh;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống quản lý khách sạn";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            menuChinh.ResumeLayout(false);
            menuChinh.PerformLayout();
            thanhTrangThai.ResumeLayout(false);
            thanhTrangThai.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuChinh;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuDanhMuc;
        private ToolStripMenuItem mnuLoaiPhong;
        private ToolStripMenuItem mnuPhong;
        private ToolStripMenuItem mnuDichVu;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuTaiKhoan;
        private ToolStripMenuItem mnuNghiepVu;
        private ToolStripMenuItem mnuSoDoPhong;
        private ToolStripMenuItem mnuDatPhong;
        private ToolStripMenuItem mnuNhanPhong;
        private ToolStripMenuItem mnuSuDungDichVu;
        private ToolStripMenuItem mnuTraPhong;
        private ToolStripMenuItem mnuHoaDon;
        private ToolStripMenuItem mnuThongKe;
        private StatusStrip thanhTrangThai;
        private ToolStripStatusLabel lblNguoiDung;
        private ToolStripStatusLabel lblVaiTro;
        private ToolStripStatusLabel lblKhoangTrong;
        private ToolStripStatusLabel lblDongHo;
        private System.Windows.Forms.Timer timerDongHo;
    }
}