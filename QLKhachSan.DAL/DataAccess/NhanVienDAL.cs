using System.Data;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.DAL.DataAccess;

public class NhanVienDAL : BaseDAL
{
    public DataTable LayTatCa() => ExecuteQuery("sp_NhanVien_LayTatCa");
    public DataTable TimKiem(string tukhoa) => ExecuteQuery("sp_NhanVien_TimKiem", ThamSo("@TuKhoa", tukhoa));
    public int Them(NhanVien nv) => Convert.ToInt32(ExecuteScalar("sp_NhanVien_Them",
        ThamSo("@HoTen", nv.HoTen),
        ThamSo("@GioiTinh", nv.GioiTinh),
        ThamSo("@NgaySinh", nv.NgaySinh),
        ThamSo("@CCCD", nv.CCCD),
        ThamSo("@SDT", nv.SDT),
        ThamSo("@ChucVu", nv.ChucVu)));
    public void Sua(NhanVien nv) => ExecuteNonQuery("sp_NhanVien_Sua",
        ThamSo("@MaNV", nv.MaNV),
        ThamSo("@HoTen", nv.HoTen),
        ThamSo("@GioiTinh", nv.GioiTinh),
        ThamSo("@NgaySinh", nv.NgaySinh),
        ThamSo("@CCCD", nv.CCCD),
        ThamSo("@SDT", nv.SDT),
        ThamSo("@ChucVu", nv.ChucVu));
    public void Xoa(int maNV) => ExecuteNonQuery("sp_NhanVien_Xoa", ThamSo("@MaNV", maNV));
}