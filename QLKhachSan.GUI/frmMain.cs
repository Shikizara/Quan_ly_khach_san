using QLKhachSan.BUS;

namespace QLKhachSan.GUI
{
    public partial class frmMain : Form
    {
        // Program đọc biến này để biết có quay lại màn hình đăng nhập không
        public bool DangXuat { get; private set; }

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            var tk = TaiKhoanBUS.NguoiDungHienTai!;
            lblNguoiDung.Text = $"Người dùng: {tk.HoTen}";
            lblVaiTro.Text = $"Vai trò: {tk.VaiTro}";
            PhanQuyen(tk.LaAdmin);
            timerDongHo.Start();
            timerDongHo_Tick(sender, e);
        }

        // Lễ tân chỉ thấy Khách hàng trong Danh mục và không thấy Thống kê
        private void PhanQuyen(bool laAdmin)
        {
            mnuLoaiPhong.Visible = laAdmin;
            mnuPhong.Visible = laAdmin;
            mnuDichVu.Visible = laAdmin;
            mnuNhanVien.Visible = laAdmin;
            mnuTaiKhoan.Visible = laAdmin;
            mnuThongKe.Visible = laAdmin;
        }

        // Mở form con bên trong form chính; nếu đã mở rồi thì đưa lên trước
        private void MoForm<T>() where T : Form, new()
        {
            var daMo = MdiChildren.OfType<T>().FirstOrDefault();
            if (daMo != null)
            {
                daMo.Activate();
                return;
            }
            var f = new T { MdiParent = this, WindowState = FormWindowState.Maximized };
            f.Show();
        }

        // Tạm thời: các chức năng chưa làm
        private void mnuChuaCo_Click(object sender, EventArgs e)
        {
            var mnu = (ToolStripMenuItem)sender;
            MessageBox.Show($"Chức năng \"{mnu.Text}\" đang được xây dựng.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            using var f = new frmDoiMatKhau();
            f.ShowDialog(this);
        }

        private void mnuLoaiPhong_Click(object sender, EventArgs e)
        {
            MoForm<frmLoaiPhong>();
        }

        private void mnuDichVu_Click(object sender, EventArgs e)
        {
            MoForm<frmDichVu>();
        }

        private void mnuPhong_Click(object sender, EventArgs e)
        {
            MoForm<frmPhong>();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            MoForm<frmKhachHang>();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            MoForm<frmNhanVien>();
        }

        private void mnuTaiKhoan_Click(object sender, EventArgs e)
        {
            MoForm<frmTaiKhoan>();
        }
        private void mnuDatPhong_Click(object? sender, EventArgs e) => MoForm<frmDatPhong>();
        private void mnuNhanPhong_Click(object? sender, EventArgs e) => MoForm<frmNhanPhong>();
        private void mnuSuDungDichVu_Click(object? sender, EventArgs e) => MoForm<frmSuDungDichVu>();
        private void mnuTraPhong_Click(object? sender, EventArgs e) => MoForm<frmTraPhong>();
        private void mnuHoaDon_Click(object? sender, EventArgs e) => MoForm<frmHoaDon>();
        private void mnuThongKe_Click(object? sender, EventArgs e) => MoForm<frmThongKe>();
        private void mnuSoDoPhong_Click(object? sender, EventArgs e) => MoForm<frmSoDoPhong>();

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            TaiKhoanBUS.DangXuat();
            DangXuat = true;
            Close();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void timerDongHo_Tick(object sender, EventArgs e)
        {
            lblDongHo.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
        }
    }
}