using System.Data;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.DAL.DataAccess;

public class PhongDAL : BaseDAL
{
    public DataTable LayTatCa() => ExecuteQuery("sp_Phong_LayTatCa");

    public DataTable TimKiem(string? soPhong, int? tang, int? maLoai, string? trangThai) =>
        ExecuteQuery("sp_Phong_TimKiem",
            ThamSo("@TuKhoa", soPhong),
            ThamSo("@Tang", tang),
            ThamSo("@MaLoai", maLoai),
            ThamSo("@TrangThai", trangThai));

    public int Them(Phong p) => Convert.ToInt32(ExecuteScalar("sp_Phong_Them",
        ThamSo("@SoPhong", p.SoPhong),
        ThamSo("@Tang", p.Tang),
        ThamSo("@MaLoai", p.MaLoai),
        ThamSo("@GhiChu", p.GhiChu)));

    public void Sua(Phong p) => ExecuteNonQuery("sp_Phong_Sua",
        ThamSo("@MaPhong", p.MaPhong),
        ThamSo("@SoPhong", p.SoPhong),
        ThamSo("@Tang", p.Tang),
        ThamSo("@MaLoai", p.MaLoai),
        ThamSo("@TrangThai", p.TrangThai),
        ThamSo("@GhiChu", p.GhiChu));

    public void Xoa(int maPhong) => ExecuteNonQuery("sp_Phong_Xoa", ThamSo("@MaPhong", maPhong));

    public void CapNhatTrangThai(int maPhong, string trangThai) =>
        ExecuteNonQuery("sp_Phong_CapNhatTrangThai",
            ThamSo("@MaPhong", maPhong), ThamSo("@TrangThai", trangThai));

    public DataTable TimPhongTrong(DateTime tuNgay, DateTime denNgay, int? maLoai) =>
        ExecuteQuery("sp_Phong_TimPhongTrong",
            ThamSo("@TuNgay", tuNgay.Date),
            ThamSo("@DenNgay", denNgay.Date),
            ThamSo("@MaLoai", maLoai));

    public DataTable LaySoDo()
    {
        ExecuteNonQuery("sp_Phong_CapNhatTheoNgay");  
        return ExecuteQuery("sp_Phong_SoDo");
    }

    public DataTable LayPhongDangO() => ExecuteQuery("sp_Phong_LayPhongDangO");
}