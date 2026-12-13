using System.Data;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.DAL.DataAccess;

public class TaiKhoanDAL : BaseDAL
{
    public DataTable LayTatCa() => ExecuteQuery("sp_TaiKhoan_LayTatCa");

    public DataTable TimKiem(string tuKhoa) =>
        ExecuteQuery("sp_TaiKhoan_TimKiem", ThamSo("@TuKhoa", tuKhoa));

    public void Them(TaiKhoan tk) => ExecuteNonQuery("sp_TaiKhoan_Them",
        ThamSo("@TenDangNhap", tk.TenDangNhap),
        ThamSo("@MatKhauHash", tk.MatKhauHush),
        ThamSo("@VaiTro", tk.VaiTro),
        ThamSo("@MaNV", tk.MaNV));

    public void Sua(TaiKhoan tk) => ExecuteNonQuery("sp_TaiKhoan_Sua",
        ThamSo("@TenDangNhap", tk.TenDangNhap),
        ThamSo("@VaiTro", tk.VaiTro),
        ThamSo("@TrangThai", tk.TrangThai));

    public void DatLaiMatKhau(string tenDangNhap, string matKhauHash) =>
        ExecuteNonQuery("sp_TaiKhoan_DatLaiMatKhau",
            ThamSo("@TenDangNhap", tenDangNhap), ThamSo("@MatKhauHash", matKhauHash));

    public void Xoa(string tenDangNhap) =>
        ExecuteNonQuery("sp_TaiKhoan_Xoa", ThamSo("@TenDangNhap", tenDangNhap));

    public TaiKhoan? DangNhap(string tenDangNhap, string matKhauHash)
    {
        var bang = ExecuteQuery("sp_TaiKhoan_DangNhap",
            ThamSo("@TenDangNhap", tenDangNhap), ThamSo("@MatKhauHash", matKhauHash));
        if (bang.Rows.Count == 0) return null;

        var dong = bang.Rows[0];
        return new TaiKhoan
        {
            TenDangNhap = dong["TenDangNhap"].ToString()!,
            VaiTro = dong["VaiTro"].ToString()!,
            TrangThai = Convert.ToBoolean(dong["TrangThai"]),
            MaNV = Convert.ToInt32(dong["MaNV"]),
            HoTen = dong["HoTen"].ToString()!
        };
    }

    public void DoiMatKhau(string tenDangNhap, string matKhauCuHash, string matKhauMoiHash) =>
        ExecuteNonQuery("sp_TaiKhoan_DoiMatKhau",
            ThamSo("@TenDangNhap", tenDangNhap),
            ThamSo("@MatKhauCuHash", matKhauCuHash),
            ThamSo("@MatKhauMoiHash", matKhauMoiHash));
}