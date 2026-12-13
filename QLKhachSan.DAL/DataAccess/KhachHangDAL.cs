using System.Data;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.DAL.DataAccess;

public class KhachHangDAL : BaseDAL
{
    public DataTable LayTatCa() => ExecuteQuery("sp_KhachHang_LayTatCa");
    public DataTable TimKiem(string tukhoa) => ExecuteQuery("sp_KhachHang_TimKiem", ThamSo("@TuKhoa", tukhoa));
    public int Them(KhachHang kh) => Convert.ToInt32(ExecuteScalar("sp_KhachHang_Them",
        ThamSo("@HoTen", kh.HoTen),
        ThamSo("@GioiTinh", kh.GioiTinh),
        ThamSo("@CCCD", kh.CCCD),
        ThamSo("@SDT", kh.SDT),
        ThamSo("@Email", kh.Email),
        ThamSo("@DiaChi", kh.DiaChi),
        ThamSo("@QuocTich", kh.QuocTich)));
    public void Sua(KhachHang kh) => ExecuteNonQuery("sp_KhachHang_Sua",
        ThamSo("@MaKH", kh.MaKH),
        ThamSo("@HoTen", kh.HoTen),
        ThamSo("@GioiTinh", kh.GioiTinh),
        ThamSo("@CCCD", kh.CCCD),
        ThamSo("@SDT", kh.SDT),
        ThamSo("@Email", kh.Email),
        ThamSo("@DiaChi", kh.DiaChi),
        ThamSo("@QuocTich", kh.QuocTich));
    public void Xoa(int maKH) => ExecuteNonQuery("sp_KhachHang_Xoa", ThamSo("@MaKH", maKH));

    public DataTable LichSu(int maKH) => ExecuteQuery("sp_KhachHang_LichSu", ThamSo("@MaKH", maKH));
}