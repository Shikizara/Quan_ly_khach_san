using System.Data;
using System.Drawing.Printing;
using QLKhachSan.BUS;
using QLKhachSan.BUS.Utilities;

namespace QLKhachSan.GUI
{
    // In hóa đơn bằng PrintDocument + xem trước (PrintPreviewDialog)
    public static class InHoaDon
    {
        public static void XemTruoc(int maHD)
        {
            var bus = new HoaDonBUS();
            DataTable tt = bus.LayThongTin(maHD);
            if (tt.Rows.Count == 0) throw new ArgumentException("Không tìm thấy hóa đơn.");
            DataRow hd = tt.Rows[0];
            DataTable dong = bus.LayDongChiTiet(maHD);

            using var doc = new PrintDocument();
            doc.DocumentName = $"HoaDon_{maHD}";
            doc.PrintPage += (s, e) => VeTrang(e.Graphics!, hd, dong);

            using var xem = new PrintPreviewDialog
            {
                Document = doc,
                Width = 900,
                Height = 1000,
                Text = $"Xem trước hóa đơn số {maHD}"
            };
            xem.ShowDialog();
        }

        private static void VeTrang(Graphics g, DataRow hd, DataTable dong)
        {
            using var fTieuDe = new Font("Segoe UI", 16, FontStyle.Bold);
            using var fDam = new Font("Segoe UI", 10, FontStyle.Bold);
            using var f = new Font("Segoe UI", 10);
            float x = 60, y = 50, phai = 780;

            g.DrawString("KHÁCH SẠN ABC", fDam, Brushes.Black, x, y); y += 22;
            g.DrawString("HÓA ĐƠN THANH TOÁN", fTieuDe, Brushes.Black, 280, y); y += 40;

            g.DrawString($"Số HĐ: {hd["MaHD"]}      Ngày lập: {Convert.ToDateTime(hd["NgayLap"]):dd/MM/yyyy HH:mm}", f, Brushes.Black, x, y); y += 20;
            g.DrawString($"Khách hàng: {hd["TenKhach"]}      CCCD: {hd["CCCD"]}      SĐT: {hd["SDT"]}", f, Brushes.Black, x, y); y += 20;
            g.DrawString($"Nhân viên lập: {hd["NhanVienLap"]}      Thanh toán: {hd["PhuongThucTT"]}", f, Brushes.Black, x, y); y += 30;

            // Bảng chi tiết
            float[] cot = { x, 400, 470, 560, 670 };
            string[] tieuDe = { "Nội dung", "SL", "ĐVT", "Đơn giá", "Thành tiền" };
            for (int i = 0; i < cot.Length; i++) g.DrawString(tieuDe[i], fDam, Brushes.Black, cot[i], y);
            y += 20;
            g.DrawLine(Pens.Black, x, y, phai, y); y += 4;
            foreach (DataRow r in dong.Rows)
            {
                g.DrawString(r["NoiDung"].ToString(), f, Brushes.Black, cot[0], y);
                g.DrawString(r["SoLuong"].ToString(), f, Brushes.Black, cot[1], y);
                g.DrawString(r["DonViTinh"].ToString(), f, Brushes.Black, cot[2], y);
                g.DrawString(Convert.ToDecimal(r["DonGia"]).ToString("N0"), f, Brushes.Black, cot[3], y);
                g.DrawString(Convert.ToDecimal(r["ThanhTien"]).ToString("N0"), f, Brushes.Black, cot[4], y);
                y += 20;
            }
            g.DrawLine(Pens.Black, x, y, phai, y); y += 10;

            void DongTien(string nhan, object giaTri, Font font)
            {
                g.DrawString(nhan, font, Brushes.Black, 470, y);
                g.DrawString(TienHelper.DinhDangVND(Convert.ToDecimal(giaTri)), font, Brushes.Black, 640, y);
                y += 20;
            }
            DongTien("Tiền phòng:", hd["TienPhong"], f);
            DongTien("Tiền dịch vụ:", hd["TienDichVu"], f);
            DongTien("Giảm giá:", hd["GiamGia"], f);
            DongTien("TỔNG CỘNG:", hd["TongTien"], fDam);
            DongTien("Đã cọc:", hd["TienCoc"], f);
            DongTien("Còn phải trả:", hd["ConPhaiTra"], fDam);
            y += 10;
            g.DrawString("Bằng chữ: " + TienHelper.DocSoThanhChu(Convert.ToDecimal(hd["TongTien"])), f, Brushes.Black, x, y);
            y += 50;
            g.DrawString("Khách hàng", fDam, Brushes.Black, 120, y);
            g.DrawString("Nhân viên", fDam, Brushes.Black, 600, y);
        }
    }
}