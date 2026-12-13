using System.Data;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.DAL.DataAccess;

public class HoaDonDAL : BaseDAL
{
    public DataTable TinhTien(int maDP) =>
        ExecuteQuery("sp_TraPhong_TinhTien", ThamSo("@MaDP", maDP));

    public DataTable ChiTietTienPhong(int maDP) =>
        ExecuteQuery("sp_TraPhong_ChiTietPhong", ThamSo("@MaDP", maDP));

    public DataTable Lap(HoaDon hd) => ExecuteQuery("sp_HoaDon_Lap",
        ThamSo("@MaDP", hd.MaDP),
        ThamSo("@MaNV", hd.MaNV),
        ThamSo("@GiamGia", hd.GiamGia),
        ThamSo("@PhuongThucTT", hd.PhuongThucTT));

    public DataTable LayDanhSach(DateTime? tuNgay, DateTime? denNgay, string? tuKhoa) =>
        ExecuteQuery("sp_HoaDon_LayDanhSach",
            ThamSo("@TuNgay", tuNgay?.Date),
            ThamSo("@DenNgay", denNgay?.Date),
            ThamSo("@TuKhoa", tuKhoa));

    public DataTable LayThongTin(int maHD) =>
        ExecuteQuery("sp_HoaDon_LayThongTin", ThamSo("@MaHD", maHD));

    public DataTable LayDongChiTiet(int maHD) =>
        ExecuteQuery("sp_HoaDon_LayDongChiTiet", ThamSo("@MaHD", maHD));
}