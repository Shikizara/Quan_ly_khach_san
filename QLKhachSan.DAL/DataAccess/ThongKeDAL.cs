using System.Data;

namespace QLKhachSan.DAL.DataAccess;

public class ThongKeDAL : BaseDAL
{
    public DataTable TongQuan(DateTime tuNgay, DateTime denNgay) =>
        ExecuteQuery("sp_ThongKe_TongQuan", ThamSo("@TuNgay", tuNgay.Date), ThamSo("@DenNgay", denNgay.Date));

    public DataTable DoanhThuTheoThang(int nam) =>
        ExecuteQuery("sp_ThongKe_DoanhThuTheoThang", ThamSo("@Nam", nam));

    public DataTable DoanhThuKhoangNgay(DateTime tuNgay, DateTime denNgay) =>
        ExecuteQuery("sp_ThongKe_DoanhThuKhoangNgay", ThamSo("@TuNgay", tuNgay.Date), ThamSo("@DenNgay", denNgay.Date));

    public DataTable HoaDonGiaTriCaoNhat(int top) =>
        ExecuteQuery("sp_HoaDon_GiaTriCaoNhat", ThamSo("@Top", top));

    public DataTable DichVuDungNhieuNhat(DateTime tuNgay, DateTime denNgay, int top) =>
        ExecuteQuery("sp_DichVu_DungNhieuNhat",
            ThamSo("@TuNgay", tuNgay.Date), ThamSo("@DenNgay", denNgay.Date), ThamSo("@Top", top));

    public DataTable KhachHangChiTieuNhieuNhat(int top) =>
        ExecuteQuery("sp_KhachHang_ChiTieuNhieuNhat", ThamSo("@Top", top));

    public DataTable CongSuatPhong(int thang, int nam) =>
        ExecuteQuery("sp_ThongKe_CongSuatPhong", ThamSo("@Thang", thang), ThamSo("@Nam", nam));

    public DataTable LoaiPhongDatNhieuNhat(DateTime tuNgay, DateTime denNgay) =>
        ExecuteQuery("sp_LoaiPhong_DatNhieuNhat", ThamSo("@TuNgay", tuNgay.Date), ThamSo("@DenNgay", denNgay.Date));
}