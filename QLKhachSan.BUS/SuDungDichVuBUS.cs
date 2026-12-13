using System.Data;
using QLKhachSan.DAL.DataAccess;

namespace QLKhachSan.BUS;

public class SuDungDichVuBUS : BaseBUS
{
    private readonly SuDungDichVuDAL _dal = new();

    public int Them(int maDP, int maPhong, int maDV, int soLuong)
    {
        KiemTraMa(maDP, "phiếu đặt");
        KiemTraMa(maPhong, "phòng");
        KiemTraMa(maDV, "dịch vụ");
        if (soLuong <= 0)
            throw new ArgumentException("Số lượng phải lớn hơn 0.");
        return _dal.Them(maDP, maPhong, maDV, soLuong);
    }

    // maPhong = null: lấy dịch vụ của mọi phòng trong phiếu
    public DataTable LayTheoPhieu(int maDP, int? maPhong)
    {
        KiemTraMa(maDP, "phiếu đặt");
        return _dal.LayTheoPhieu(maDP, maPhong);
    }

    public void Xoa(int maSD)
    {
        KiemTraMa(maSD, "dòng dịch vụ");
        _dal.Xoa(maSD);
    }
}