using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.GUI
{
    public partial class frmPhong : Form
    {
        private readonly PhongBUS _bus = new();
        private readonly LoaiPhongBUS _loaiBus = new();
        private const string TatCa = "(Tất cả)";

        public frmPhong()
        {
            InitializeComponent();
        }

        private void frmPhong_Load(object sender, EventArgs e)
        {
            try
            {
                NapComboBox();
                TaiDuLieu(_bus.LayTatCa());
                LamMoiForm();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        // Nạp dữ liệu cho các ComboBox
        private void NapComboBox()
        {
            DataTable loai = _loaiBus.LayTatCa();

            // ComboBox nhập liệu: chỉ các loại phòng thật
            cboLoaiPhong.DataSource = loai;
            cboLoaiPhong.DisplayMember = "TenLoai";
            cboLoaiPhong.ValueMember = "MaLoai";

            // ComboBox lọc: thêm dòng "(Tất cả)" có mã 0 ở đầu
            DataTable locLoai = loai.Copy();
            DataRow tatCa = locLoai.NewRow();
            tatCa["MaLoai"] = 0;
            tatCa["TenLoai"] = TatCa;
            locLoai.Rows.InsertAt(tatCa, 0);
            cboLocLoai.DataSource = locLoai;
            cboLocLoai.DisplayMember = "TenLoai";
            cboLocLoai.ValueMember = "MaLoai";

            cboTrangThai.Items.AddRange(Phong.CacTrangThai);
            cboLocTrangThai.Items.Add(TatCa);
            cboLocTrangThai.Items.AddRange(Phong.CacTrangThai);
            cboLocTrangThai.SelectedIndex = 0;
        }

        private void TaiDuLieu(DataTable bang)
        {
            dgvPhong.DataSource = bang;
            dgvPhong.Columns["MaPhong"]!.HeaderText = "Mã";
            dgvPhong.Columns["SoPhong"]!.HeaderText = "Số phòng";
            dgvPhong.Columns["Tang"]!.HeaderText = "Tầng";
            dgvPhong.Columns["TrangThai"]!.HeaderText = "Trạng thái";
            dgvPhong.Columns["GhiChu"]!.HeaderText = "Ghi chú";
            dgvPhong.Columns["MaLoai"]!.Visible = false;
            dgvPhong.Columns["TenLoai"]!.HeaderText = "Loại phòng";
            dgvPhong.Columns["GiaTheoDem"]!.HeaderText = "Giá/đêm";
            dgvPhong.Columns["GiaTheoDem"]!.DefaultCellStyle.Format = "N0";
            dgvPhong.Columns["SoNguoiToiDa"]!.HeaderText = "Số người";
        }

        private Phong LayTuForm()
        {
            return new Phong
            {
                MaPhong = int.TryParse(txtMaPhong.Text, out int ma) ? ma : 0,
                SoPhong = txtSoPhong.Text,
                Tang = (int)nudTang.Value,
                MaLoai = cboLoaiPhong.SelectedValue is int maLoai ? maLoai : 0,
                TrangThai = cboTrangThai.SelectedItem?.ToString() ?? "Trống",
                GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim()
            };
        }

        private void LamMoiForm()
        {
            txtMaPhong.Clear();
            txtSoPhong.Clear();
            nudTang.Value = 1;
            if (cboLoaiPhong.Items.Count > 0) cboLoaiPhong.SelectedIndex = 0;
            cboTrangThai.SelectedItem = "Trống";
            cboTrangThai.Enabled = false;   // phòng mới luôn là "Trống"
            txtGhiChu.Clear();
            dgvPhong.ClearSelection();
            txtSoPhong.Focus();
        }

        private static void BaoLoi(Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dong = dgvPhong.Rows[e.RowIndex];
            txtMaPhong.Text = dong.Cells["MaPhong"].Value!.ToString();
            txtSoPhong.Text = dong.Cells["SoPhong"].Value!.ToString();
            nudTang.Value = Convert.ToDecimal(dong.Cells["Tang"].Value);
            cboLoaiPhong.SelectedValue = Convert.ToInt32(dong.Cells["MaLoai"].Value);
            cboTrangThai.SelectedItem = dong.Cells["TrangThai"].Value!.ToString();
            cboTrangThai.Enabled = true;    // phòng đã có thì được đổi trạng thái khi sửa
            txtGhiChu.Text = dong.Cells["GhiChu"].Value?.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int maMoi = _bus.Them(LayTuForm());
                MessageBox.Show($"Đã thêm phòng (mã {maMoi}).", "Thông báo");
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
                MessageBox.Show("Đã cập nhật phòng.", "Thông báo");
                TaiDuLieu(_bus.LayTatCa());
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                var p = LayTuForm();
                if (p.MaPhong > 0 && MessageBox.Show($"Xóa phòng {p.SoPhong}?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                _bus.Xoa(p.MaPhong);
                TaiDuLieu(_bus.LayTatCa());
                LamMoiForm();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            cboLocLoai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            TaiDuLieu(_bus.LayTatCa());
            LamMoiForm();
        }

        // Lọc kết hợp: số phòng + loại phòng + trạng thái
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                int? maLoai = cboLocLoai.SelectedValue is int ma && ma > 0 ? ma : null;
                string? trangThai = cboLocTrangThai.SelectedIndex > 0
                    ? cboLocTrangThai.SelectedItem!.ToString() : null;
                TaiDuLieu(_bus.TimKiem(txtTimKiem.Text, null, maLoai, trangThai));
            }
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