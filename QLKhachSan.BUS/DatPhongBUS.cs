using System.Data;
using QLKhachSan.DAL.DataAccess;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.BUS;

public class DatPhongBUS : BaseBUS
{
    private readonly DatPhongDAL _dal = new();

    // Mã nhân viên đang đăng nhập (người lập phiếu)
    private static int MaNVHienTai()
        => TaiKhoanBUS.NguoiDungHienTai?.MaNV
           ?? throw new InvalidOperationException("Bạn chưa đăng nhập.");

    public int DatPhong(DatPhong dp)
    {
        if (dp.NgayNhanDuKien.Date < DateTime.Today)
            throw new ArgumentException("Ngày nhận phòng không được ở quá khứ.");
        dp.MaNV = MaNVHienTai();
        dp.DanhSachMaPhong = dp.DanhSachMaPhong.Distinct().ToList();
        KiemTra(dp);
        return _dal.Them(dp);
    }

    public void Huy(int maDP)
    {
        KiemTraMa(maDP, "phiếu đặt");
        _dal.Huy(maDP);
    }

    public DataTable LayDanhSach(string? trangThai, string? tuKhoa)
    {
        trangThai = string.IsNullOrWhiteSpace(trangThai) ? null : trangThai;
        tuKhoa = string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim();
        return _dal.LayDanhSach(trangThai, tuKhoa);
    }

    public DataTable LayChiTiet(int maDP)
    {
        KiemTraMa(maDP, "phiếu đặt");
        return _dal.LayChiTiet(maDP);
    }

    // Nhận phòng cho khách đã đặt trước
    public void NhanPhong(int maDP)
    {
        KiemTraMa(maDP, "phiếu đặt");
        _dal.NhanPhong(maDP);
    }

    // Khách vãng lai: nhận phòng ngay hôm nay, không cần đặt trước
    public int NhanPhongVangLai(DatPhong dp)
    {
        dp.MaNV = MaNVHienTai();
        dp.NgayNhanDuKien = DateTime.Today;
        dp.DanhSachMaPhong = dp.DanhSachMaPhong.Distinct().ToList();
        KiemTra(dp);
        return _dal.NhanPhongVangLai(dp);
    }
}