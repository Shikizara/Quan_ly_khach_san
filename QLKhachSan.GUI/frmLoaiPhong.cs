using QLKhachSan.BUS;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.GUI
{
    public partial class frmLoaiPhong : Form
    {
        private readonly LoaiPhongBUS _bus = new();

        public frmLoaiPhong()
        {
            InitializeComponent();
        }

        private void frmLoaiPhong_Load(object sender, EventArgs e)
        {
            TaiDuLieu(_bus.LayTatCa());
        }

        // Đổ dữ liệu vào bảng và đặt tên cột tiếng Việt
        private void TaiDuLieu(System.Data.DataTable bang)
        {
            dgvLoaiPhong.DataSource = bang;
            dgvLoaiPhong.Columns["MaLoai"]!.HeaderText = "Mã";
            dgvLoaiPhong.Columns["TenLoai"]!.HeaderText = "Tên loại phòng";
            dgvLoaiPhong.Columns["SoNguoiToiDa"]!.HeaderText = "Số người tối đa";
            dgvLoaiPhong.Columns["GiaTheoDem"]!.HeaderText = "Giá theo đêm";
            dgvLoaiPhong.Columns["GiaTheoDem"]!.DefaultCellStyle.Format = "N0";
            dgvLoaiPhong.Columns["MoTa"]!.HeaderText = "Mô tả";
        }

        // Gom dữ liệu trên form thành 1 đối tượng LoaiPhong
        private LoaiPhong LayTuForm()
        {
            return new LoaiPhong
            {
                MaLoai = int.TryParse(txtMaLoai.Text, out int ma) ? ma : 0,
                TenLoai = txtTenLoai.Text,
                SoNguoiToiDa = (int)nudSoNguoi.Value,
                GiaTheoDem = nudGia.Value,
                MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? null : txtMoTa.Text.Trim()
            };
        }

        private void LamMoiForm()
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            nudSoNguoi.Value = 1;
            nudGia.Value = 0;
            txtMoTa.Clear();
            dgvLoaiPhong.ClearSelection();
            txtTenLoai.Focus();
        }

        private static void BaoLoi(Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Bấm vào 1 dòng thì đưa dữ liệu lên các ô nhập
        private void dgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dong = dgvLoaiPhong.Rows[e.RowIndex];
            txtMaLoai.Text = dong.Cells["MaLoai"].Value!.ToString();
            txtTenLoai.Text = dong.Cells["TenLoai"].Value!.ToString();
            nudSoNguoi.Value = Convert.ToDecimal(dong.Cells["SoNguoiToiDa"].Value);
            nudGia.Value = Convert.ToDecimal(dong.Cells["GiaTheoDem"].Value);
            txtMoTa.Text = dong.Cells["MoTa"].Value?.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int maMoi = _bus.Them(LayTuForm());
                MessageBox.Show($"Đã thêm loại phòng (mã {maMoi}).", "Thông báo");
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
                MessageBox.Show("Đã cập nhật loại phòng.", "Thông báo");
                TaiDuLieu(_bus.LayTatCa());
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                var lp = LayTuForm();
                if (lp.MaLoai > 0 && MessageBox.Show($"Xóa loại phòng \"{lp.TenLoai}\"?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                _bus.Xoa(lp.MaLoai);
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

        // Nhấn Enter trong ô tìm kiếm = bấm nút Tìm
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