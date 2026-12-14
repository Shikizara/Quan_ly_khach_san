using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.BUS.Utilities;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.GUI
{
    public partial class frmTraPhong : Form
    {
        private readonly DatPhongBUS _datBus = new();
        private readonly HoaDonBUS _hoaDonBus = new();
        private readonly SuDungDichVuBUS _dichVuBus = new();

        private int _maDP;
        private decimal _tongTruocGiam, _tienCoc;

        public frmTraPhong()
        {
            InitializeComponent();
        }

        private void frmTraPhong_Load(object sender, EventArgs e)
        {
            cboPhuongThuc.Items.AddRange(HoaDon.CacPhuongThuc);
            cboPhuongThuc.SelectedIndex = 0;
            try { TaiPhieu(); }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void TaiPhieu()
        {
            dgvPhieu.DataSource = _datBus.LayDanhSach("Đã nhận", null);
            dgvPhieu.Columns["MaDP"]!.HeaderText = "Mã phiếu";
            dgvPhieu.Columns["NgayDat"]!.Visible = false;
            dgvPhieu.Columns["NgayNhanDuKien"]!.HeaderText = "Ngày nhận";
            dgvPhieu.Columns["NgayTraDuKien"]!.HeaderText = "Dự kiến trả";
            dgvPhieu.Columns["TienCoc"]!.HeaderText = "Tiền cọc";
            dgvPhieu.Columns["TienCoc"]!.DefaultCellStyle.Format = "N0";
            dgvPhieu.Columns["TrangThai"]!.Visible = false;
            dgvPhieu.Columns["MaKH"]!.Visible = false;
            dgvPhieu.Columns["TenKhach"]!.HeaderText = "Khách hàng";
            dgvPhieu.Columns["SDT"]!.HeaderText = "SĐT";
            dgvPhieu.Columns["NhanVienLap"]!.HeaderText = "Nhân viên";
            dgvPhieu.Columns["DanhSachPhong"]!.HeaderText = "Phòng";
            if (dgvPhieu.Rows.Count == 0) XoaThongTin();
        }

        private void dgvPhieu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPhieu.CurrentRow == null) return;
            try
            {
                _maDP = Convert.ToInt32(dgvPhieu.CurrentRow.Cells["MaDP"].Value);

                dgvTienPhong.DataSource = _hoaDonBus.ChiTietTienPhong(_maDP);
                dgvTienPhong.Columns["SoPhong"]!.HeaderText = "Phòng";
                dgvTienPhong.Columns["TenLoai"]!.HeaderText = "Loại";
                dgvTienPhong.Columns["NgayNhanThucTe"]!.HeaderText = "Nhận";
                dgvTienPhong.Columns["NgayTra"]!.HeaderText = "Trả";
                dgvTienPhong.Columns["SoDem"]!.HeaderText = "Đêm";
                dgvTienPhong.Columns["DonGia"]!.HeaderText = "Đơn giá";
                dgvTienPhong.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
                dgvTienPhong.Columns["ThanhTien"]!.HeaderText = "Thành tiền";
                dgvTienPhong.Columns["ThanhTien"]!.DefaultCellStyle.Format = "N0";

                dgvDichVu.DataSource = _dichVuBus.LayTheoPhieu(_maDP, null);
                dgvDichVu.Columns["MaSD"]!.Visible = false;
                dgvDichVu.Columns["MaDP"]!.Visible = false;
                dgvDichVu.Columns["SoPhong"]!.HeaderText = "Phòng";
                dgvDichVu.Columns["TenDV"]!.HeaderText = "Dịch vụ";
                dgvDichVu.Columns["DonViTinh"]!.Visible = false;
                dgvDichVu.Columns["SoLuong"]!.HeaderText = "SL";
                dgvDichVu.Columns["DonGia"]!.Visible = false;
                dgvDichVu.Columns["ThanhTien"]!.HeaderText = "Thành tiền";
                dgvDichVu.Columns["ThanhTien"]!.DefaultCellStyle.Format = "N0";
                dgvDichVu.Columns["NgaySuDung"]!.Visible = false;

                DataRow tien = _hoaDonBus.TinhTien(_maDP).Rows[0];
                lblTienPhong.Text = TienHelper.DinhDangVND(Convert.ToDecimal(tien["TienPhong"]));
                lblTienDichVu.Text = TienHelper.DinhDangVND(Convert.ToDecimal(tien["TienDichVu"]));
                _tienCoc = Convert.ToDecimal(tien["TienCoc"]);
                lblTienCoc.Text = TienHelper.DinhDangVND(_tienCoc);
                _tongTruocGiam = Convert.ToDecimal(tien["TongTruocGiam"]);
                nudGiamGia.Value = 0;
                TinhLaiTong();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void nudGiamGia_ValueChanged(object sender, EventArgs e) => TinhLaiTong();

        private void TinhLaiTong()
        {
            decimal tong = _tongTruocGiam - nudGiamGia.Value;
            lblTong.Text = TienHelper.DinhDangVND(tong);
            decimal conLai = tong - _tienCoc;
            lblConLai.Text = conLai >= 0
                ? TienHelper.DinhDangVND(conLai)
                : "Trả lại khách " + TienHelper.DinhDangVND(-conLai);
        }

        private void XoaThongTin()
        {
            _maDP = 0;
            _tongTruocGiam = _tienCoc = 0;
            dgvTienPhong.DataSource = null;
            dgvDichVu.DataSource = null;
            lblTienPhong.Text = lblTienDichVu.Text = lblTienCoc.Text = "0 ₫";
            nudGiamGia.Value = 0;
            TinhLaiTong();
        }

        private void btnTraPhong_Click(object sender, EventArgs e)
        {
            if (_maDP == 0)
            {
                MessageBox.Show("Hãy chọn phiếu cần trả phòng.", "Thông báo");
                return;
            }
            if (MessageBox.Show($"Trả phòng và lập hóa đơn cho phiếu số {_maDP}?\nTổng cộng: {lblTong.Text}",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                var hd = new HoaDon
                {
                    MaDP = _maDP,
                    GiamGia = nudGiamGia.Value,
                    PhuongThucTT = cboPhuongThuc.Text
                };
                DataRow kq = _hoaDonBus.Lap(hd).Rows[0];
                int maHD = Convert.ToInt32(kq["MaHD"]);

                if (MessageBox.Show($"Đã lập hóa đơn số {maHD}.\nBạn có muốn in hóa đơn không?",
                        "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    InHoaDon.XemTruoc(maHD);

                TaiPhieu();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private static void BaoLoi(Exception ex)
            => MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}