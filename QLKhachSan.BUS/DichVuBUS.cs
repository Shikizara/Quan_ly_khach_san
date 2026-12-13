using System.Data;
using QLKhachSan.DAL.DataAccess;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.BUS;

public class DichVuBUS : BaseBUS
{
    private readonly DichVuDAL _dal = new();

    public DataTable LayTatCa() => _dal.LayTatCa();

    public DataTable TimKiem(string? tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
            return _dal.LayTatCa();
        return _dal.TimKiem(tuKhoa.Trim());
    }

    public int Them(DichVu dv)
    {
        LamSach(dv);
        KiemTra(dv);
        return _dal.Them(dv);
    }

    public void Sua(DichVu dv)
    {
        KiemTraMa(dv.MaDV, "dịch vụ");
        LamSach(dv);
        KiemTra(dv);
        _dal.Sua(dv);
    }

    public void Xoa(int maDV)
    {
        KiemTraMa(maDV, "dịch vụ");
        _dal.Xoa(maDV);
    }

    private static void LamSach(DichVu dv)
    {
        dv.TenDV = dv.TenDV.Trim();
        dv.DonViTinh = dv.DonViTinh.Trim();
    }
}