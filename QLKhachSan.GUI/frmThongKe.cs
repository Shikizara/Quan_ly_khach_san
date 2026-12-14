using System.Data;
using QLKhachSan.BUS;
using QLKhachSan.BUS.Utilities;

namespace QLKhachSan.GUI
{
    public partial class frmThongKe : Form
    {
        private readonly ThongKeBUS _bus = new();

        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            dtpTu.Value = DateTime.Today.AddMonths(-6);
            dtpDen.Value = DateTime.Today;
            nudNam.Maximum = nudNamCS.Maximum = DateTime.Today.Year;
            nudNam.Value = nudNamCS.Value = DateTime.Today.Year;
            nudThang.Value = DateTime.Today.Month;
            bieuDo.TieuDe = "Doanh thu theo tháng (triệu đồng)";

            XemKhoangNgay();
            XemTheoNam();
            XemCongSuat();
            try
            {
                HienThi(dgvKhachHang, _bus.KhachHangChiTieuNhieuNhat(10));
                HienThi(dgvHoaDonTop, _bus.HoaDonGiaTriCaoNhat(10));
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        // Gán dữ liệu và định dạng mọi cột số tiền
        private static void HienThi(DataGridView dgv, DataTable bang)
        {
            dgv.DataSource = bang;
            foreach (DataColumn c in bang.Columns)
                if (c.DataType == typeof(decimal))
                    dgv.Columns[c.ColumnName]!.DefaultCellStyle.Format = "N0";
        }

        // Các thống kê phụ thuộc khoảng ngày
        private void XemKhoangNgay()
        {
            try
            {
                DateTime tu = dtpTu.Value.Date, den = dtpDen.Value.Date;
                DataRow tq = _bus.TongQuan(tu, den).Rows[0];
                lblSoHD.Text = $"Số hóa đơn: {tq["SoHoaDon"]}";
                lblDoanhThu.Text = $"Doanh thu: {TienHelper.DinhDangVND(Convert.ToDecimal(tq["DoanhThu"]))}";
                lblDTPhong.Text = $"Tiền phòng: {TienHelper.DinhDangVND(Convert.ToDecimal(tq["DoanhThuPhong"]))}";
                lblDTDichVu.Text = $"Tiền dịch vụ: {TienHelper.DinhDangVND(Convert.ToDecimal(tq["DoanhThuDichVu"]))}";
                lblSoKhach.Text = $"Số khách: {tq["SoKhach"]}";

                HienThi(dgvDichVu, _bus.DichVuDungNhieuNhat(tu, den, 10));
                HienThi(dgvLoaiPhong, _bus.LoaiPhongDatNhieuNhat(tu, den));
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void XemTheoNam()
        {
            try
            {
                DataTable bang = _bus.DoanhThuTheoThang((int)nudNam.Value);
                HienThi(dgvDoanhThu, bang);
                string[] nhan = bang.AsEnumerable().Select(r => "T" + r["Thang"]).ToArray();
                decimal[] giaTri = bang.AsEnumerable().Select(r => Convert.ToDecimal(r["DoanhThu"])).ToArray();
                bieuDo.TieuDe = $"Doanh thu theo tháng năm {nudNam.Value} (triệu đồng)";
                bieuDo.NapDuLieu(nhan, giaTri);
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void XemCongSuat()
        {
            try { HienThi(dgvCongSuat, _bus.CongSuatPhong((int)nudThang.Value, (int)nudNamCS.Value)); }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private void btnXem_Click(object sender, EventArgs e) => XemKhoangNgay();
        private void btnXemNam_Click(object sender, EventArgs e) => XemTheoNam();
        private void btnXemCongSuat_Click(object sender, EventArgs e) => XemCongSuat();

        // Xuất bảng của tab đang mở ra Excel
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            var dgv = tabThongKe.SelectedTab?.Controls.OfType<DataGridView>().FirstOrDefault();
            if (dgv?.DataSource is not DataTable bang) return;

            using var luu = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"ThongKe_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (luu.ShowDialog() != DialogResult.OK) return;
            try
            {
                ExcelHelper.XuatExcel(bang, luu.FileName, "ThongKe");
                MessageBox.Show("Xuất Excel thành công.", "Thông báo");
            }
            catch (Exception ex) { BaoLoi(ex); }
        }

        private static void BaoLoi(Exception ex)
            => MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}