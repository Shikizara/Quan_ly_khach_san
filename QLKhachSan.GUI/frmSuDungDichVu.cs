using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.BUS.Utilities;

namespace QLKhachSan.GUI
{
    public partial class frmSuDungDichVu : Form
    {
        private readonly SuDungDichVuBUS _bus = new();
        private readonly PhongBUS _phongBus = new();
        private readonly DichVuBUS _dichVuBus = new();

        // Phòng đang chọn (thuộc phiếu nào)
        private int _maDP, _maPhong;

        public frmSuDungDichVu()
        {
            InitializeComponent();
        }

        private void frmSuDungDichVu_Load(object sender, EventArgs e)
        {
            try
            {
                cboDichVu.DataSource = _dichVuBus.LayTatCa();
                cboDichVu.DisplayMember = "TenDV";
                cboDichVu.ValueMember = "MaDV";
                TaiPhongDangO();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void TaiPhongDangO()
        {
            dgvPhongDangO.DataSource = _phongBus.LayPhongDangO();
            dgvPhongDangO.Columns["MaDP"]!.HeaderText = "Phiếu";
            dgvPhongDangO.Columns["MaPhong"]!.Visible = false;
            dgvPhongDangO.Columns["SoPhong"]!.HeaderText = "Phòng";
            dgvPhongDangO.Columns["TenLoai"]!.HeaderText = "Loại";
            dgvPhongDangO.Columns["TenKhach"]!.HeaderText = "Khách";
            dgvPhongDangO.Columns["NgayNhanThucTe"]!.HeaderText = "Nhận lúc";
            dgvPhongDangO.Columns["NgayTraDuKien"]!.HeaderText = "Dự kiến trả";
        }

        private void dgvPhongDangO_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPhongDangO.CurrentRow == null) return;
            _maDP = Convert.ToInt32(dgvPhongDangO.CurrentRow.Cells["MaDP"].Value);
            _maPhong = Convert.ToInt32(dgvPhongDangO.CurrentRow.Cells["MaPhong"].Value);
            lblPhongChon.Text = $"Phòng {dgvPhongDangO.CurrentRow.Cells["SoPhong"].Value} - " +
                                $"{dgvPhongDangO.CurrentRow.Cells["TenKhach"].Value}";
            TaiDaDung();
        }

        private void TaiDaDung()
        {
            try
            {
                DataTable bang = _bus.LayTheoPhieu(_maDP, _maPhong);
                dgvDaDung.DataSource = bang;
                dgvDaDung.Columns["MaSD"]!.Visible = false;
                dgvDaDung.Columns["MaDP"]!.Visible = false;
                dgvDaDung.Columns["SoPhong"]!.Visible = false;
                dgvDaDung.Columns["TenDV"]!.HeaderText = "Dịch vụ";
                dgvDaDung.Columns["DonViTinh"]!.HeaderText = "ĐVT";
                dgvDaDung.Columns["SoLuong"]!.HeaderText = "SL";
                dgvDaDung.Columns["DonGia"]!.HeaderText = "Đơn giá";
                dgvDaDung.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
                dgvDaDung.Columns["ThanhTien"]!.HeaderText = "Thành tiền";
                dgvDaDung.Columns["ThanhTien"]!.DefaultCellStyle.Format = "N0";
                dgvDaDung.Columns["NgaySuDung"]!.HeaderText = "Ngày dùng";

                decimal tong = bang.AsEnumerable().Sum(r => r.Field<decimal>("ThanhTien"));
                lblTongDV.Text = $"Tổng tiền dịch vụ: {TienHelper.DinhDangVND(tong)}";
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int maDV = cboDichVu.SelectedValue is int ma ? ma : 0;
                _bus.Them(_maDP, _maPhong, maDV, (int)nudSoLuong.Value);
                nudSoLuong.Value = 1;
                TaiDaDung();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDaDung.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn dòng dịch vụ cần xóa.", "Thông báo");
                return;
            }
            if (MessageBox.Show("Xóa dòng dịch vụ này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                _bus.Xoa(Convert.ToInt32(dgvDaDung.CurrentRow.Cells["MaSD"].Value));
                TaiDaDung();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private static void BaoLoi(Exception ex)
            => MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}