using System.Data;
using QLKhachSan.DAL.DataAccess;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.BUS;

public class LoaiPhongBUS : BaseBUS
{
    private readonly LoaiPhongDAL _dal = new();

    public DataTable LayTatCa() => _dal.LayTatCa();

    public DataTable TimKiem(string? tuKhoa)
    {
        // Ô tìm kiếm trống thì hiện tất cả
        if (string.IsNullOrWhiteSpace(tuKhoa))
            return _dal.LayTatCa();
        return _dal.TimKiem(tuKhoa.Trim());
    }

    public int Them(LoaiPhong lp)
    {
        lp.TenLoai = lp.TenLoai.Trim();
        KiemTra(lp);
        return _dal.Them(lp);
    }

    public void Sua(LoaiPhong lp)
    {
        KiemTraMa(lp.MaLoai, "loại phòng");
        lp.TenLoai = lp.TenLoai.Trim();
        KiemTra(lp);
        _dal.Sua(lp);
    }

    public void Xoa(int maLoai)
    {
        KiemTraMa(maLoai, "loại phòng");
        _dal.Xoa(maLoai);
    }
}