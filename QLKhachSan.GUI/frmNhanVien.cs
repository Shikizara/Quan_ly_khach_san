using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.GUI
{
    public partial class frmNhanVien : Form
    {
        private readonly NhanVienBUS _bus = new();

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            // Chọn sẵn hoặc gõ chức vụ khác
            cboChucVu.Items.AddRange(new object[] { "Quản lý", "Lễ tân", "Buồng phòng", "Kế toán", "Bảo vệ" });
            try
            {
                TaiDuLieu(_bus.LayTatCa());
                LamMoiForm();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void TaiDuLieu(DataTable bang)
        {
            dgvNhanVien.DataSource = bang;
            dgvNhanVien.Columns["MaNV"]!.HeaderText = "Mã";
            dgvNhanVien.Columns["HoTen"]!.HeaderText = "Họ tên";
            dgvNhanVien.Columns["GioiTinh"]!.HeaderText = "Giới tính";
            dgvNhanVien.Columns["NgaySinh"]!.HeaderText = "Ngày sinh";
            dgvNhanVien.Columns["NgaySinh"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvNhanVien.Columns["CCCD"]!.HeaderText = "CCCD";
            dgvNhanVien.Columns["SDT"]!.HeaderText = "SĐT";
            dgvNhanVien.Columns["ChucVu"]!.HeaderText = "Chức vụ";
            dgvNhanVien.Columns["TenDangNhap"]!.HeaderText = "Tài khoản";
        }

        private NhanVien LayTuForm()
        {
            return new NhanVien
            {
                MaNV = int.TryParse(txtMaNV.Text, out int ma) ? ma : 0,
                HoTen = txtHoTen.Text,
                GioiTinh = cboGioiTinh.SelectedItem?.ToString() ?? "",
                // Ô ngày sinh không tick = không nhập ngày sinh
                NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : null,
                CCCD = txtCCCD.Text,
                SDT = txtSDT.Text,
                ChucVu = cboChucVu.Text
            };
        }

        private void LamMoiForm()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            cboGioiTinh.SelectedIndex = 0;
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
            dtpNgaySinh.Checked = false;
            txtCCCD.Clear();
            txtSDT.Clear();
            cboChucVu.Text = "Lễ tân";
            dgvNhanVien.ClearSelection();
            txtHoTen.Focus();
        }

        private static void BaoLoi(Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dong = dgvNhanVien.Rows[e.RowIndex];
            txtMaNV.Text = dong.Cells["MaNV"].Value!.ToString();
            txtHoTen.Text = dong.Cells["HoTen"].Value!.ToString();
            cboGioiTinh.SelectedItem = dong.Cells["GioiTinh"].Value!.ToString();
            if (dong.Cells["NgaySinh"].Value is DateTime ngaySinh)
            {
                dtpNgaySinh.Value = ngaySinh;
                dtpNgaySinh.Checked = true;
            }
            else
            {
                dtpNgaySinh.Checked = false;
            }
            txtCCCD.Text = dong.Cells["CCCD"].Value!.ToString();
            txtSDT.Text = dong.Cells["SDT"].Value!.ToString();
            cboChucVu.Text = dong.Cells["ChucVu"].Value!.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int maMoi = _bus.Them(LayTuForm());
                MessageBox.Show($"Đã thêm nhân viên (mã {maMoi}).", "Thông báo");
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
                MessageBox.Show("Đã cập nhật nhân viên.", "Thông báo");
                TaiDuLieu(_bus.LayTatCa());
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                var nv = LayTuForm();
                if (nv.MaNV > 0 && MessageBox.Show($"Xóa nhân viên \"{nv.HoTen}\"?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                _bus.Xoa(nv.MaNV);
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