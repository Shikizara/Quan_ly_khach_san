using System.Data;
using QLKhachSan.DAL.DataAccess;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.BUS;

public class PhongBUS : BaseBUS
{
    private readonly PhongDAL _dal = new();

    public DataTable LayTatCa() => _dal.LayTatCa();

    // Các điều kiện để trống (null) nghĩa là không lọc theo điều kiện đó
    public DataTable TimKiem(string? soPhong, int? tang, int? maLoai, string? trangThai)
    {
        soPhong = string.IsNullOrWhiteSpace(soPhong) ? null : soPhong.Trim();
        trangThai = string.IsNullOrWhiteSpace(trangThai) ? null : trangThai;
        return _dal.TimKiem(soPhong, tang, maLoai, trangThai);
    }

    public int Them(Phong p)
    {
        p.SoPhong = p.SoPhong.Trim();
        KiemTra(p);
        return _dal.Them(p);
    }

    public void Sua(Phong p)
    {
        KiemTraMa(p.MaPhong, "phòng");
        p.SoPhong = p.SoPhong.Trim();
        KiemTra(p);
        _dal.Sua(p);
    }

    public void Xoa(int maPhong)
    {
        KiemTraMa(maPhong, "phòng");
        _dal.Xoa(maPhong);
    }

    public void CapNhatTrangThai(int maPhong, string trangThai)
    {
        KiemTraMa(maPhong, "phòng");
        if (!Phong.CacTrangThai.Contains(trangThai))
            throw new ArgumentException("Trạng thái phòng không hợp lệ.");
        _dal.CapNhatTrangThai(maPhong, trangThai);
    }

    public DataTable TimPhongTrong(DateTime tuNgay, DateTime denNgay, int? maLoai)
    {
        if (tuNgay.Date < DateTime.Today)
            throw new ArgumentException("Ngày nhận phòng không được ở quá khứ.");
        if (denNgay.Date <= tuNgay.Date)
            throw new ArgumentException("Ngày trả phải sau ngày nhận ít nhất 1 ngày.");
        return _dal.TimPhongTrong(tuNgay, denNgay, maLoai);
    }

    public DataTable LaySoDo() => _dal.LaySoDo();

    public DataTable LayPhongDangO() => _dal.LayPhongDangO();
}