using  System.Data;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.DAL.DataAccess;

public class DichVuDAL : BaseDAL
{
    public DataTable LayTatCa() => ExecuteQuery("sp_DichVu_LayTatCa");

    public DataTable TimKiem(string tukhoa) => ExecuteQuery("sp_DichVu_TimKiem", ThamSo("@TuKhoa", tukhoa));
    public int Them(DichVu dv) => Convert.ToInt32(ExecuteScalar("sp_DichVu_Them",
        ThamSo("@TenDV", dv.TenDV),
        ThamSo("@DonViTinh", dv.DonViTinh),
        ThamSo("@DonGia", dv.DonGia)));

    public void Sua(DichVu dv) => ExecuteNonQuery("sp_DichVu_Sua",
        ThamSo("@MaDV", dv.MaDV),
        ThamSo("@TenDV", dv.TenDV),
        ThamSo("@DonViTinh", dv.DonViTinh),
        ThamSo("@DonGia", dv.DonGia));
    public void Xoa(int maDV) => ExecuteNonQuery("sp_DichVu_Xoa", ThamSo("@MaDV", maDV));
}