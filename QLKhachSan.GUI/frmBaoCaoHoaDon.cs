using System.Data;
using Microsoft.Reporting.WinForms;
using QLKhachSan.BUS;

namespace QLKhachSan.GUI
{
    // Form hiển thị báo cáo hóa đơn (file BaoCaoHoaDon.rdlc) bằng điều khiển ReportViewer
    public partial class frmBaoCaoHoaDon : Form
    {
        private readonly HoaDonBUS _bus = new();
        private readonly int _maHD;

        public frmBaoCaoHoaDon(int maHD)
        {
            InitializeComponent();
            _maHD = maHD;
            Text = $"Báo cáo hóa đơn HD{maHD}";
        }

        private void frmBaoCaoHoaDon_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu qua BUS (gọi sp_HoaDon_LayDongChiTiet và sp_HoaDon_LayThongTin)
                DataTable chiTiet = _bus.LayDongChiTiet(_maHD);
                DataTable thongTin = _bus.LayThongTin(_maHD);
                if (thongTin.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn.", "Thông báo");
                    Close();
                    return;
                }

                // 2. Tương ứng thuộc tính "Choose Report": chọn file báo cáo .rdlc
                rpvHoaDon.LocalReport.ReportPath =
                    Path.Combine(AppContext.BaseDirectory, "BaoCaoHoaDon.rdlc");

                // 3. Tương ứng thuộc tính "Choose Data Source": gắn dữ liệu vào các DataSet
                //    Tên "DataSet1", "DataSet2" phải trùng tên DataSet khai báo trong file .rdlc
                rpvHoaDon.LocalReport.DataSources.Clear();
                rpvHoaDon.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", chiTiet));
                rpvHoaDon.LocalReport.DataSources.Add(new ReportDataSource("DataSet2", thongTin));

                // 4. Hiển thị dạng trang in và nạp báo cáo
                rpvHoaDon.SetDisplayMode(DisplayMode.PrintLayout);
                rpvHoaDon.ZoomMode = ZoomMode.PageWidth;
                rpvHoaDon.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
