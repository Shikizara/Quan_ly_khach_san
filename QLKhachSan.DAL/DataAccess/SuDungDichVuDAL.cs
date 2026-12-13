using System.Data;

namespace QLKhachSan.DAL.DataAccess;

public class SuDungDichVuDAL : BaseDAL
{
    public int Them(int maDP, int maPhong, int maDV, int soLuong) =>
        Convert.ToInt32(ExecuteScalar("sp_SuDungDichVu_Them",
            ThamSo("@MaDP", maDP),
            ThamSo("@MaPhong", maPhong),
            ThamSo("@MaDV", maDV),
            ThamSo("@SoLuong", soLuong)));

    public DataTable LayTheoPhieu(int maDP, int? maPhong) =>
        ExecuteQuery("sp_SuDungDichVu_LayTheoPhieu",
            ThamSo("@MaDP", maDP), ThamSo("@MaPhong", maPhong));

    public void Xoa(int maSD) => ExecuteNonQuery("sp_SuDungDichVu_Xoa", ThamSo("@MaSD", maSD));
}