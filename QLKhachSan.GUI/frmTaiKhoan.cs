using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.GUI
{
    public partial class frmTaiKhoan : Form
    {
        private readonly TaiKhoanBUS _bus = new();
        private readonly NhanVienBUS _nvBus = new();

        public frmTaiKhoan()
        {
            InitializeComponent();
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            cboVaiTro.Items.AddRange(new object[] { "Admin", "Lễ tân" });
            try
            {
                cboNhanVien.DataSource = _nvBus.LayTatCa();
                cboNhanVien.DisplayMember = "HoTen";
                cboNhanVien.ValueMember = "MaNV";
                TaiDuLieu(_bus.LayTatCa());
                LamMoiForm();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void TaiDuLieu(DataTable bang)
        {
            dgvTaiKhoan.DataSource = bang;
            dgvTaiKhoan.Columns["TenDangNhap"]!.HeaderText = "Tên đăng nhập";
            dgvTaiKhoan.Columns["VaiTro"]!.HeaderText = "Vai trò";
            dgvTaiKhoan.Columns["TrangThai"]!.HeaderText = "Hoạt động";
            dgvTaiKhoan.Columns["MaNV"]!.HeaderText = "Mã NV";
            dgvTaiKhoan.Columns["HoTen"]!.HeaderText = "Nhân viên";
        }

        private TaiKhoan LayTuForm()
        {
            return new TaiKhoan
            {
                TenDangNhap = txtTenDangNhap.Text,
                MaNV = cboNhanVien.SelectedValue is int maNV ? maNV : 0,
                VaiTro = cboVaiTro.SelectedItem?.ToString() ?? "Lễ tân",
                TrangThai = chkHoatDong.Checked
            };
        }

        // Chế độ thêm mới: được nhập tên đăng nhập và chọn nhân viên
        private void LamMoiForm()
        {
            txtTenDangNhap.Clear();
            txtTenDangNhap.ReadOnly = false;
            cboNhanVien.Enabled = true;
            if (cboNhanVien.Items.Count > 0) cboNhanVien.SelectedIndex = 0;
            cboVaiTro.SelectedItem = "Lễ tân";
            chkHoatDong.Checked = true;
            txtMatKhau.Clear();
            txtNhapLai.Clear();
            dgvTaiKhoan.ClearSelection();
            txtTenDangNhap.Focus();
        }

        private static void BaoLoi(Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Chọn 1 tài khoản: khóa tên đăng nhập và nhân viên, chỉ cho sửa vai trò/trạng thái
        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dong = dgvTaiKhoan.Rows[e.RowIndex];
            txtTenDangNhap.Text = dong.Cells["TenDangNhap"].Value!.ToString();
            txtTenDangNhap.ReadOnly = true;
            cboNhanVien.SelectedValue = Convert.ToInt32(dong.Cells["MaNV"].Value);
            cboNhanVien.Enabled = false;
            cboVaiTro.SelectedItem = dong.Cells["VaiTro"].Value!.ToString();
            chkHoatDong.Checked = Convert.ToBoolean(dong.Cells["TrangThai"].Value);
            txtMatKhau.Clear();
            txtNhapLai.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTenDangNhap.ReadOnly)
                    throw new ArgumentException("Bấm \"Làm mới\" trước khi thêm tài khoản mới.");
                _bus.Them(LayTuForm(), txtMatKhau.Text, txtNhapLai.Text);
                MessageBox.Show("Đã tạo tài khoản.", "Thông báo");
                TaiDuLieu(_bus.LayTatCa());
                LamMoiForm();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                _bus.Sua(LayTuForm());
                MessageBox.Show("Đã cập nhật tài khoản.", "Thông báo");
                TaiDuLieu(_bus.LayTatCa());
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnDatLaiMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                _bus.DatLaiMatKhau(txtTenDangNhap.Text, txtMatKhau.Text, txtNhapLai.Text);
                MessageBox.Show($"Đã đặt lại mật khẩu cho \"{txtTenDangNhap.Text}\".", "Thông báo");
                txtMatKhau.Clear();
                txtNhapLai.Clear();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string ten = txtTenDangNhap.Text;
                if (!string.IsNullOrWhiteSpace(ten) && MessageBox.Show($"Xóa tài khoản \"{ten}\"?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                _bus.Xoa(ten);
                TaiDuLieu(_bus.LayTatCa());
                LamMoiForm();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            TaiDuLieu(_bus.LayTatCa());
            LamMoiForm();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try { TaiDuLieu(_bus.TimKiem(txtTimKiem.Text)); }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnTimKiem_Click(sender, e);
                e.SuppressKeyPress = true;
            }
        }
    }
}