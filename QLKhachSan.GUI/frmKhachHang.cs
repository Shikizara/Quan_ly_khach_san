using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.GUI
{
    public partial class frmKhachHang : Form
    {
        private readonly KhachHangBUS _bus = new();

        public frmKhachHang()
        {
            InitializeComponent();
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            try
            {
                TaiDuLieu(_bus.LayTatCa());
                LamMoiForm();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void TaiDuLieu(DataTable bang)
        {
            dgvKhachHang.DataSource = bang;
            dgvKhachHang.Columns["MaKH"]!.HeaderText = "Mã";
            dgvKhachHang.Columns["HoTen"]!.HeaderText = "Họ tên";
            dgvKhachHang.Columns["GioiTinh"]!.HeaderText = "Giới tính";
            dgvKhachHang.Columns["CCCD"]!.HeaderText = "CCCD/Hộ chiếu";
            dgvKhachHang.Columns["SDT"]!.HeaderText = "SĐT";
            dgvKhachHang.Columns["Email"]!.HeaderText = "Email";
            dgvKhachHang.Columns["DiaChi"]!.HeaderText = "Địa chỉ";
            dgvKhachHang.Columns["QuocTich"]!.HeaderText = "Quốc tịch";
        }

        private KhachHang LayTuForm()
        {
            return new KhachHang
            {
                MaKH = int.TryParse(txtMaKH.Text, out int ma) ? ma : 0,
                HoTen = txtHoTen.Text,
                GioiTinh = cboGioiTinh.SelectedItem?.ToString() ?? "",
                CCCD = txtCCCD.Text,
                SDT = txtSDT.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                QuocTich = string.IsNullOrWhiteSpace(txtQuocTich.Text) ? "Việt Nam" : txtQuocTich.Text.Trim()
            };
        }

        private void LamMoiForm()
        {
            txtMaKH.Clear();
            txtHoTen.Clear();
            cboGioiTinh.SelectedIndex = 0;
            txtCCCD.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            txtQuocTich.Text = "Việt Nam";
            dgvKhachHang.ClearSelection();
            txtHoTen.Focus();
        }

        private static void BaoLoi(Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dong = dgvKhachHang.Rows[e.RowIndex];
            txtMaKH.Text = dong.Cells["MaKH"].Value!.ToString();
            txtHoTen.Text = dong.Cells["HoTen"].Value!.ToString();
            cboGioiTinh.SelectedItem = dong.Cells["GioiTinh"].Value!.ToString();
            txtCCCD.Text = dong.Cells["CCCD"].Value!.ToString();
            txtSDT.Text = dong.Cells["SDT"].Value!.ToString();
            txtEmail.Text = dong.Cells["Email"].Value?.ToString();
            txtDiaChi.Text = dong.Cells["DiaChi"].Value?.ToString();
            txtQuocTich.Text = dong.Cells["QuocTich"].Value!.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int maMoi = _bus.Them(LayTuForm());
                MessageBox.Show($"Đã thêm khách hàng (mã {maMoi}).", "Thông báo");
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
                MessageBox.Show("Đã cập nhật khách hàng.", "Thông báo");
                TaiDuLieu(_bus.LayTatCa());
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                var kh = LayTuForm();
                if (kh.MaKH > 0 && MessageBox.Show($"Xóa khách hàng \"{kh.HoTen}\"?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                _bus.Xoa(kh.MaKH);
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

        // Mở một cửa sổ nhỏ (tạo bằng code) hiện lịch sử lưu trú của khách đang chọn
        private void btnLichSu_Click(object sender, EventArgs e)
        {
            try
            {
                int maKH = int.TryParse(txtMaKH.Text, out int ma) ? ma : 0;
                DataTable lichSu = _bus.LichSu(maKH);

                using var f = new Form
                {
                    Text = $"Lịch sử lưu trú - {txtHoTen.Text}",
                    Size = new Size(900, 400),
                    StartPosition = FormStartPosition.CenterParent
                };
                var dgv = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    RowHeadersVisible = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = SystemColors.Window,
                    DataSource = lichSu
                };
                f.Controls.Add(dgv);
                f.Shown += (s, ev) =>
                {
                    dgv.Columns["MaDP"]!.HeaderText = "Mã phiếu";
                    dgv.Columns["NgayDat"]!.HeaderText = "Ngày đặt";
                    dgv.Columns["SoPhong"]!.HeaderText = "Phòng";
                    dgv.Columns["TenLoai"]!.HeaderText = "Loại";
                    dgv.Columns["NgayNhanThucTe"]!.HeaderText = "Nhận phòng";
                    dgv.Columns["NgayTraThucTe"]!.HeaderText = "Trả phòng";
                    dgv.Columns["TrangThai"]!.HeaderText = "Trạng thái";
                    dgv.Columns["TongTien"]!.HeaderText = "Tổng tiền";
                    dgv.Columns["TongTien"]!.DefaultCellStyle.Format = "N0";
                };
                f.ShowDialog(this);
            }
            catch (Exception ex) { BaoLoi(ex); }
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