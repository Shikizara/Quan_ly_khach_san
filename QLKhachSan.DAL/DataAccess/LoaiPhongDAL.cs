using System.Data;
using Microsoft.Data.SqlClient;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.DAL.DataAccess;

public class LoaiPhongDAL : BaseDAL
{
    public DataTable LayTatCa() => ExecuteQuery("LoaiPhong_LayTatCa");
    
    public DataTable TimKiem(string tukhoa) => ExecuteQuery("LoaiPhong_TimKiem", new SqlParameter("@TuKhoa", tukhoa));

    public int Them(LoaiPhong lp) => Convert.ToInt32(ExecuteScalar("sp_LoaiPhong_Them",
        new SqlParameter("@TenLoai", lp.TenLoai),
        new SqlParameter("@SoNgoiToiDa", lp.SoNguoiToiDa),
        new SqlParameter("@GiaTheoDem", lp.GiaTheoDem),
        new SqlParameter("@MoTa", lp.Mota)));
    
    public void Sua(LoaiPhong lp) => ExcuteNonQuery("sp_LoaiPhong_Sua",
        new SqlParameter("@MaLoai", lp.MaLoai),
        new SqlParameter("@TenLoai", lp.TenLoai),
        new SqlParameter("@SoNguoiToiDa", lp.SoNguoiToiDa),
        new SqlParameter("@GiaTheoDem", lp.GiaTheoDem),
        new SqlParameter("@MoTa", (object?)lp.Mota ?? DBNull.Value));

    public void Xoa(int maLoai) => ExcuteNonQuery("sp_LoaiPhong_Xoa", new SqlParameter("@MaLoai", maLoai));
}
