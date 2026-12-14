using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.BUS.Utilities;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.GUI
{
    public partial class frmDatPhong : Form
    {
        private readonly DatPhongBUS _bus = new();
        private readonly PhongBUS _phongBus = new();
        private readonly KhachHangBUS _khachBus = new();
        private readonly LoaiPhongBUS _loaiBus = new();
        private const string TatCa = "(Tất cả)";

        public frmDatPhong()
        {
            InitializeComponent();
        }

        private void frmDatPhong_Load(object sender, EventArgs e)
        {
            try
            {
                NapKhachHang();

                DataTable loai = _loaiBus.LayTatCa();
                DataRow tatCa = loai.NewRow();
                tatCa["MaLoai"] = 0;
                tatCa["TenLoai"] = TatCa;
                loai.Rows.InsertAt(tatCa, 0);
                cboLoaiPhong.DataSource = loai;
                cboLoaiPhong.DisplayMember = "TenLoai";
                cboLoaiPhong.ValueMember = "MaLoai";

                dtpNhan.MinDate = DateTime.Today;
                dtpNhan.Value = DateTime.Today;
                dtpTra.Value = DateTime.Today.AddDays(1);

                cboLocTrangThai.Items.AddRange(new object[] { TatCa, "Đã đặt", "Đã nhận", "Đã trả", "Đã hủy" });
                cboLocTrangThai.SelectedIndex = 1;      // mặc định xem phiếu "Đã đặt"
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        // ComboBox khách hàng hiển thị "Họ tên - CCCD"
        private void NapKhachHang()
        {
            DataTable kh = _khachBus.LayTatCa();
            kh.Columns.Add("HienThi", typeof(string), "HoTen + ' - ' + CCCD");
            cboKhachHang.DataSource = kh;
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "MaKH";
        }

        private void btnKhachMoi_Click(object sender, EventArgs e)
        {
            using var f = new frmKhachHang();
            f.ShowDialog(this);
            NapKhachHang();
        }

        // Đổi ngày thì danh sách phòng trống cũ không còn đúng
        private void dtpNgay_ValueChanged(object sender, EventArgs e)
        {
            if (dtpTra.Value.Date <= dtpNhan.Value.Date)
                dtpTra.Value = dtpNhan.Value.Date.AddDays(1);
            dgvPhongTrong.DataSource = null;
            CapNhatTamTinh();
        }

        private void btnTimPhong_Click(object sender, EventArgs e)
        {
            try
            {
                int maLoai = cboLoaiPhong.SelectedValue is int ma ? ma : 0;
                DataTable bang = _phongBus.TimPhongTrong(dtpNhan.Value.Date, dtpTra.Value.Date,
                                                         maLoai == 0 ? null : maLoai);
                dgvPhongTrong.DataSource = bang;
                dgvPhongTrong.Columns["MaPhong"]!.Visible = false;
                dgvPhongTrong.Columns["MaLoai"]!.Visible = false;
                dgvPhongTrong.Columns["SoPhong"]!.HeaderText = "Số phòng";
                dgvPhongTrong.Columns["Tang"]!.HeaderText = "Tầng";
                dgvPhongTrong.Columns["TenLoai"]!.HeaderText = "Loại phòng";
                dgvPhongTrong.Columns["SoNguoiToiDa"]!.HeaderText = "Số người";
                dgvPhongTrong.Columns["GiaTheoDem"]!.HeaderText = "Giá/đêm";
                dgvPhongTrong.Columns["GiaTheoDem"]!.DefaultCellStyle.Format = "N0";
                dgvPhongTrong.ClearSelection();
                if (bang.Rows.Count == 0)
                    MessageBox.Show("Không còn phòng trống trong khoảng ngày này.", "Thông báo");
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void dgvPhongTrong_SelectionChanged(object sender, EventArgs e) => CapNhatTamTinh();

        // Tạm tính = tổng giá các phòng đang chọn x số đêm
        private void CapNhatTamTinh()
        {
            int soDem = NgayHelper.TinhSoDem(dtpNhan.Value, dtpTra.Value);
            decimal tong = 0;
            foreach (DataGridViewRow r in dgvPhongTrong.SelectedRows)
                tong += Convert.ToDecimal(r.Cells["GiaTheoDem"].Value) * soDem;
            lblTamTinh.Text = $"Đã chọn {dgvPhongTrong.SelectedRows.Count} phòng, {soDem} đêm. " +
                              $"Tạm tính: {TienHelper.DinhDangVND(tong)}";
        }

        private void btnDatPhong_Click(object sender, EventArgs e)
        {
            try
            {
                var dp = new DatPhong
                {
                    MaKH = cboKhachHang.SelectedValue is int maKH ? maKH : 0,
                    NgayNhanDuKien = dtpNhan.Value.Date,
                    NgayTraDuKien = dtpTra.Value.Date,
                    TienCoc = nudTienCoc.Value
                };
                foreach (DataGridViewRow r in dgvPhongTrong.SelectedRows)
                    dp.DanhSachMaPhong.Add(Convert.ToInt32(r.Cells["MaPhong"].Value));

                if (MessageBox.Show($"Đặt {dp.DanhSachMaPhong.Count} phòng cho khách {cboKhachHang.Text}?",
                        "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                int maDP = _bus.DatPhong(dp);
                MessageBox.Show($"Đặt phòng thành công. Mã phiếu: {maDP}", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvPhongTrong.DataSource = null;
                nudTienCoc.Value = 0;
                CapNhatTamTinh();
                TaiPhieu();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void TaiPhieu()
        {
            string? trangThai = cboLocTrangThai.SelectedIndex <= 0 ? null : cboLocTrangThai.Text;
            dgvPhieu.DataSource = _bus.LayDanhSach(trangThai, txtTimKiem.Text);
            dgvPhieu.Columns["MaDP"]!.HeaderText = "Mã phiếu";
            dgvPhieu.Columns["NgayDat"]!.HeaderText = "Ngày đặt";
            dgvPhieu.Columns["NgayNhanDuKien"]!.HeaderText = "Ngày nhận";
            dgvPhieu.Columns["NgayTraDuKien"]!.HeaderText = "Ngày trả";
            dgvPhieu.Columns["TienCoc"]!.HeaderText = "Tiền cọc";
            dgvPhieu.Columns["TienCoc"]!.DefaultCellStyle.Format = "N0";
            dgvPhieu.Columns["TrangThai"]!.HeaderText = "Trạng thái";
            dgvPhieu.Columns["MaKH"]!.Visible = false;
            dgvPhieu.Columns["TenKhach"]!.HeaderText = "Khách hàng";
            dgvPhieu.Columns["SDT"]!.HeaderText = "SĐT";
            dgvPhieu.Columns["NhanVienLap"]!.HeaderText = "Nhân viên";
            dgvPhieu.Columns["DanhSachPhong"]!.HeaderText = "Phòng";
        }

        private void btnTim_Click(object? sender, EventArgs e)
        {
            try { TaiPhieu(); }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (dgvPhieu.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn phiếu cần hủy.", "Thông báo");
                return;
            }
            int maDP = Convert.ToInt32(dgvPhieu.CurrentRow.Cells["MaDP"].Value);
            if (MessageBox.Show($"Hủy phiếu đặt số {maDP}?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                _bus.Huy(maDP);
                TaiPhieu();
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private static void BaoLoi(Exception ex)
            => MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}