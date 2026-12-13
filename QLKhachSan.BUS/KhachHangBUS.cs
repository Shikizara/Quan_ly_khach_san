using System.Data;
using QLKhachSan.BUS.Utilities;
using QLKhachSan.DAL.DataAccess;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.BUS;

public class KhachHangBUS : BaseBUS
{
    private readonly KhachHangDAL _dal = new();

    public DataTable LayTatCa() => _dal.LayTatCa();

    public DataTable TimKiem(string? tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
            return _dal.LayTatCa();
        return _dal.TimKiem(tuKhoa.Trim());
    }

    public DataTable LichSu(int maKH)
    {
        KiemTraMa(maKH, "khách hàng");
        return _dal.LichSu(maKH);
    }

    public int Them(KhachHang kh)
    {
        LamSachVaKiemTra(kh);
        return _dal.Them(kh);
    }

    public void Sua(KhachHang kh)
    {
        KiemTraMa(kh.MaKH, "khách hàng");
        LamSachVaKiemTra(kh);
        _dal.Sua(kh);
    }

    public void Xoa(int maKH)
    {
        KiemTraMa(maKH, "khách hàng");
        _dal.Xoa(maKH);
    }

    private static void LamSachVaKiemTra(KhachHang kh)
    {
        kh.HoTen = kh.HoTen.Trim();
        kh.CCCD = kh.CCCD.Trim();
        kh.SDT = kh.SDT.Trim();
        kh.Email = string.IsNullOrWhiteSpace(kh.Email) ? null : kh.Email.Trim();
        kh.DiaChi = string.IsNullOrWhiteSpace(kh.DiaChi) ? null : kh.DiaChi.Trim();

        KiemTra(kh);   // phần chung: Nguoi + KhachHang

        // Khách Việt Nam phải có CCCD 12 số; khách nước ngoài dùng hộ chiếu
        if (kh.QuocTich == "Việt Nam" && !ValidationHelper.LaCCCDHopLe(kh.CCCD))
            throw new ArgumentException("CCCD phải gồm đúng 12 chữ số.");
        if (!ValidationHelper.LaSoDienThoaiHopLe(kh.SDT))
            throw new ArgumentException("Số điện thoại phải gồm 10 số và bắt đầu bằng 0.");
        if (!ValidationHelper.LaEmailHopLe(kh.Email))
            throw new ArgumentException("Email không đúng định dạng.");
    }
}