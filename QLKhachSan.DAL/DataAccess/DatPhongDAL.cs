using System.Data;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.DAL.DataAccess;

public class DatPhongDAL : BaseDAL
{
    public int Them(DatPhong dp) => Convert.ToInt32(ExecuteScalar("sp_DatPhong_Them",
        ThamSo("@MaKH", dp.MaKH),
        ThamSo("@MaNV", dp.MaNV),
        ThamSo("@NgayNhanDuKien", dp.NgayNhanDuKien.Date),
        ThamSo("@NgayTraDuKien", dp.NgayTraDuKien.Date),
        ThamSo("@TienCoc", dp.TienCoc),
        ThamSo("@DanhSachPhong", dp.ChuoiMaPhong)));

    public void Huy(int maDP) => ExecuteNonQuery("sp_DatPhong_Huy", ThamSo("@MaDP", maDP));

    public DataTable LayDanhSach(string? trangThai, string? tuKhoa) =>
        ExecuteQuery("sp_DatPhong_LayDanhSach",
            ThamSo("@TrangThai", trangThai), ThamSo("@TuKhoa", tuKhoa));

    public DataTable LayChiTiet(int maDP) =>
        ExecuteQuery("sp_DatPhong_LayChiTiet", ThamSo("@MaDP", maDP));

    public void NhanPhong(int maDP) => ExecuteNonQuery("sp_NhanPhong", ThamSo("@MaDP", maDP));

    public int NhanPhongVangLai(DatPhong dp) => Convert.ToInt32(ExecuteScalar("sp_NhanPhong_VangLai",
        ThamSo("@MaKH", dp.MaKH),
        ThamSo("@MaNV", dp.MaNV),
        ThamSo("@NgayTraDuKien", dp.NgayTraDuKien.Date),
        ThamSo("@TienCoc", dp.TienCoc),
        ThamSo("@DanhSachPhong", dp.ChuoiMaPhong)));
}