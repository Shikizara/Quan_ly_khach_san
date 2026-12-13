using System.Data;
using QLKhachSan.DAL.DataAccess;

namespace QLKhachSan.BUS;

public class ThongKeBUS : BaseBUS
{
    private readonly ThongKeDAL _dal = new();

    private static void KiemTraKhoangNgay(DateTime tuNgay, DateTime denNgay)
    {
        if (tuNgay.Date > denNgay.Date)
            throw new ArgumentException("Từ ngày phải trước hoặc bằng đến ngày.");
    }

    private static void KiemTraTop(int top)
    {
        if (top <= 0)
            throw new ArgumentException("Số dòng hiển thị phải lớn hơn 0.");
    }

    public DataTable TongQuan(DateTime tuNgay, DateTime denNgay)
    {
        KiemTraKhoangNgay(tuNgay, denNgay);
        return _dal.TongQuan(tuNgay, denNgay);
    }

    public DataTable DoanhThuTheoThang(int nam)
    {
        if (nam < 2000 || nam > DateTime.Today.Year)
            throw new ArgumentException("Năm không hợp lệ.");
        return _dal.DoanhThuTheoThang(nam);
    }

    public DataTable DoanhThuKhoangNgay(DateTime tuNgay, DateTime denNgay)
    {
        KiemTraKhoangNgay(tuNgay, denNgay);
        return _dal.DoanhThuKhoangNgay(tuNgay, denNgay);
    }

    public DataTable HoaDonGiaTriCaoNhat(int top)
    {
        KiemTraTop(top);
        return _dal.HoaDonGiaTriCaoNhat(top);
    }

    public DataTable DichVuDungNhieuNhat(DateTime tuNgay, DateTime denNgay, int top)
    {
        KiemTraKhoangNgay(tuNgay, denNgay);
        KiemTraTop(top);
        return _dal.DichVuDungNhieuNhat(tuNgay, denNgay, top);
    }

    public DataTable KhachHangChiTieuNhieuNhat(int top)
    {
        KiemTraTop(top);
        return _dal.KhachHangChiTieuNhieuNhat(top);
    }

    public DataTable CongSuatPhong(int thang, int nam)
    {
        if (thang < 1 || thang > 12)
            throw new ArgumentException("Tháng phải từ 1 đến 12.");
        return _dal.CongSuatPhong(thang, nam);
    }

    public DataTable LoaiPhongDatNhieuNhat(DateTime tuNgay, DateTime denNgay)
    {
        KiemTraKhoangNgay(tuNgay, denNgay);
        return _dal.LoaiPhongDatNhieuNhat(tuNgay, denNgay);
    }
}