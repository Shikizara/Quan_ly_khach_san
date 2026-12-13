using System.Data;
using QLKhachSan.DAL.DataAccess;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.BUS;

public class HoaDonBUS : BaseBUS
{
    private readonly HoaDonDAL _dal = new();

    // Xem trước tiền trước khi trả phòng (chưa lưu gì)
    public DataTable TinhTien(int maDP)
    {
        KiemTraMa(maDP, "phiếu đặt");
        return _dal.TinhTien(maDP);
    }

    public DataTable ChiTietTienPhong(int maDP)
    {
        KiemTraMa(maDP, "phiếu đặt");
        return _dal.ChiTietTienPhong(maDP);
    }

    // Trả phòng + lập hóa đơn; trả về dòng hóa đơn vừa tạo
    public DataTable Lap(HoaDon hd)
    {
        hd.MaNV = TaiKhoanBUS.NguoiDungHienTai?.MaNV
                  ?? throw new InvalidOperationException("Bạn chưa đăng nhập.");
        KiemTra(hd);

        // Giảm giá không được lớn hơn tổng tiền
        DataTable tien = _dal.TinhTien(hd.MaDP);
        decimal tong = Convert.ToDecimal(tien.Rows[0]["TongTruocGiam"]);
        if (hd.GiamGia > tong)
            throw new ArgumentException("Giảm giá không được lớn hơn tổng tiền.");

        return _dal.Lap(hd);
    }

    public DataTable LayDanhSach(DateTime? tuNgay, DateTime? denNgay, string? tuKhoa)
    {
        if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
            throw new ArgumentException("Từ ngày phải trước hoặc bằng đến ngày.");
        tuKhoa = string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim();
        return _dal.LayDanhSach(tuNgay, denNgay, tuKhoa);
    }

    // Dùng cho form in hóa đơn
    public DataTable LayThongTin(int maHD)
    {
        KiemTraMa(maHD, "hóa đơn");
        return _dal.LayThongTin(maHD);
    }

    public DataTable LayDongChiTiet(int maHD)
    {
        KiemTraMa(maHD, "hóa đơn");
        return _dal.LayDongChiTiet(maHD);
    }
}