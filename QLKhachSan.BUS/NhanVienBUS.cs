using System.Data;
using QLKhachSan.BUS.Utilities;
using QLKhachSan.DAL.DataAccess;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.BUS;

public class NhanVienBUS : BaseBUS
{
    private readonly NhanVienDAL _dal = new();

    public DataTable LayTatCa() => _dal.LayTatCa();

    public DataTable TimKiem(string? tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
            return _dal.LayTatCa();
        return _dal.TimKiem(tuKhoa.Trim());
    }

    public int Them(NhanVien nv)
    {
        LamSachVaKiemTra(nv);
        return _dal.Them(nv);
    }

    public void Sua(NhanVien nv)
    {
        KiemTraMa(nv.MaNV, "nhân viên");
        LamSachVaKiemTra(nv);
        _dal.Sua(nv);
    }

    public void Xoa(int maNV)
    {
        KiemTraMa(maNV, "nhân viên");
        _dal.Xoa(maNV);
    }

    private static void LamSachVaKiemTra(NhanVien nv)
    {
        nv.HoTen = nv.HoTen.Trim();
        nv.CCCD = nv.CCCD.Trim();
        nv.SDT = nv.SDT.Trim();
        nv.ChucVu = nv.ChucVu.Trim();

        KiemTra(nv);   // phần chung: Nguoi + NhanVien

        if (!ValidationHelper.LaCCCDHopLe(nv.CCCD))
            throw new ArgumentException("CCCD phải gồm đúng 12 chữ số.");
        if (!ValidationHelper.LaSoDienThoaiHopLe(nv.SDT))
            throw new ArgumentException("Số điện thoại phải gồm 10 số và bắt đầu bằng 0.");
        if (nv.NgaySinh.HasValue && nv.NgaySinh.Value.AddYears(18) > DateTime.Today)
            throw new ArgumentException("Nhân viên phải đủ 18 tuổi.");
    }
}