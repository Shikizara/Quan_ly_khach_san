using System.Data;
using Microsoft.Data.SqlClient;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.DAL.DataAccess;

public class LoaiPhongDAL : BaseDAL
{
    public DataTable LayTatCa() => ExecuteQuery("sp_LoaiPhong_LayTatCa");
    
    public DataTable TimKiem(string tukhoa) => ExecuteQuery("sp_LoaiPhong_TimKiem", new SqlParameter("@TuKhoa", tukhoa));

    public int Them(LoaiPhong lp) => Convert.ToInt32(ExecuteScalar("sp_LoaiPhong_Them",
        new SqlParameter("@TenLoai", lp.TenLoai),
        new SqlParameter("@SoNguoiToiDa", lp.SoNguoiToiDa),
        new SqlParameter("@GiaTheoDem", lp.GiaTheoDem),
        new SqlParameter("@MoTa", (object?)lp.MoTa ?? DBNull.Value)));
    
    public void Sua(LoaiPhong lp) => ExecuteNonQuery("sp_LoaiPhong_Sua",
        new SqlParameter("@MaLoai", lp.MaLoai),
        new SqlParameter("@TenLoai", lp.TenLoai),
        new SqlParameter("@SoNguoiToiDa", lp.SoNguoiToiDa),
        new SqlParameter("@GiaTheoDem", lp.GiaTheoDem),
        new SqlParameter("@MoTa", (object?)lp.MoTa ?? DBNull.Value));

    public void Xoa(int maLoai) => ExecuteNonQuery("sp_LoaiPhong_Xoa", new SqlParameter("@MaLoai", maLoai));
}
