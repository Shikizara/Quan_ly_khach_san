using QLKhachSan.BUS;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.GUI
{
    public partial class frmDichVu : Form
    {
        private readonly DichVuBUS _bus = new();

        public frmDichVu()
        {
            InitializeComponent();
        }

        private void frmDichVu_Load(object sender, EventArgs e)
        {
            TaiDuLieu(_bus.LayTatCa());
        }

        // Đổ dữ liệu vào bảng và đặt tên cột tiếng Việt
        private void TaiDuLieu(System.Data.DataTable bang)
        {
            dgvDichVu.DataSource = bang;
            dgvDichVu.Columns["MaDV"]!.HeaderText = "Mã";
            dgvDichVu.Columns["TenDV"]!.HeaderText = "Tên dịch vụ";
            dgvDichVu.Columns["DonViTinh"]!.HeaderText = "Đơn vị tính";
            dgvDichVu.Columns["DonGia"]!.HeaderText = "Đơn giá";
            dgvDichVu.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
        }

        // Gom dữ liệu trên form thành 1 đối tượng DichVu
        private DichVu LayTuForm()
        {
            return new DichVu
            {
                MaDV = int.TryParse(txtMaDV.Text, out int ma) ? ma : 0,
                TenDV = txtTenDV.Text,
                DonViTinh = txtDonViTinh.Text,
                DonGia = nudDonGia.Value
            };
        }

        private void LamMoiForm()
        {
            txtMaDV.Clear();
            txtTenDV.Clear();
            txtDonViTinh.Clear();
            nudDonGia.Value = 0;
            dgvDichVu.ClearSelection();
            txtTenDV.Focus();
        }

        private static void BaoLoi(Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Bấm vào 1 dòng thì đưa dữ liệu lên các ô nhập
        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dong = dgvDichVu.Rows[e.RowIndex];
            txtMaDV.Text = dong.Cells["MaDV"].Value!.ToString();
            txtTenDV.Text = dong.Cells["TenDV"].Value!.ToString();
            txtDonViTinh.Text = dong.Cells["DonViTinh"].Value!.ToString();
            nudDonGia.Value = Convert.ToDecimal(dong.Cells["DonGia"].Value);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int maMoi = _bus.Them(LayTuForm());
                MessageBox.Show($"Đã thêm dịch vụ (mã {maMoi}).", "Thông báo");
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
                MessageBox.Show("Đã cập nhật dịch vụ.", "Thông báo");
                TaiDuLieu(_bus.LayTatCa());
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                var dv = LayTuForm();
                if (dv.MaDV > 0 && MessageBox.Show($"Xóa dịch vụ \"{dv.TenDV}\"?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                _bus.Xoa(dv.MaDV);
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