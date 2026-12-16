using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.BUS.Utilities;

namespace QLKhachSan.GUI
{
    public partial class frmHoaDon : Form
    {
        private readonly HoaDonBUS _bus = new();

        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dtpTu.Value = DateTime.Today.AddMonths(-1);
            dtpDen.Value = DateTime.Today;
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                DataTable bang = _bus.LayDanhSach(
                    dtpTu.Checked ? dtpTu.Value.Date : null,
                    dtpDen.Checked ? dtpDen.Value.Date : null,
                    txtTimKiem.Text);
                dgvHoaDon.DataSource = bang;
                dgvHoaDon.Columns["MaHD"]!.HeaderText = "Số HĐ";
                dgvHoaDon.Columns["NgayLap"]!.HeaderText = "Ngày lập";
                dgvHoaDon.Columns["NgayLap"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvHoaDon.Columns["MaDP"]!.HeaderText = "Phiếu";
                dgvHoaDon.Columns["TenKhach"]!.HeaderText = "Khách hàng";
                dgvHoaDon.Columns["SDT"]!.HeaderText = "SĐT";
                foreach (string cot in new[] { "TienPhong", "TienDichVu", "GiamGia", "TongTien" })
                    dgvHoaDon.Columns[cot]!.DefaultCellStyle.Format = "N0";
                dgvHoaDon.Columns["TienPhong"]!.HeaderText = "Tiền phòng";
                dgvHoaDon.Columns["TienDichVu"]!.HeaderText = "Tiền DV";
                dgvHoaDon.Columns["GiamGia"]!.HeaderText = "Giảm giá";
                dgvHoaDon.Columns["TongTien"]!.HeaderText = "Tổng tiền";
                dgvHoaDon.Columns["PhuongThucTT"]!.HeaderText = "Thanh toán";
                dgvHoaDon.Columns["NhanVienLap"]!.HeaderText = "Nhân viên";

                decimal tong = bang.AsEnumerable().Sum(r => r.Field<decimal>("TongTien"));
                lblTong.Text = $"{bang.Rows.Count} hóa đơn. Tổng doanh thu: {TienHelper.DinhDangVND(tong)}";
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnTim_Click(object sender, EventArgs e) => TaiDuLieu();

        private void InDongDangChon()
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn hóa đơn cần in.", "Thông báo");
                return;
            }
            try { InHoaDon.XemTruoc(Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["MaHD"].Value)); }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnIn_Click(object sender, EventArgs e) => InDongDangChon();

        private void dgvHoaDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) InDongDangChon();
        }

        // Mở báo cáo RDLC (frmBaoCaoHoaDon) của hóa đơn đang chọn
        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn hóa đơn cần xem báo cáo.", "Thông báo");
                return;
            }
            int maHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["MaHD"].Value);
            using var f = new frmBaoCaoHoaDon(maHD);
            f.ShowDialog();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.DataSource is not DataTable bang) return;
            using var luu = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"HoaDon_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (luu.ShowDialog() != DialogResult.OK) return;
            try
            {
                ExcelHelper.XuatExcel(bang, luu.FileName, "HoaDon");
                MessageBox.Show("Xuất Excel thành công.", "Thông báo");
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private static void BaoLoi(Exception ex)
            => MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}