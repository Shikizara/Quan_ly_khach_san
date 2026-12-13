using System.Data;
using QLKhachSan.BUS.Utilities;
using QLKhachSan.DAL.DataAccess;
using QLKhachSan.DAL.Entities;

namespace QLKhachSan.BUS;

public class TaiKhoanBUS : BaseBUS
{
    private readonly TaiKhoanDAL _dal = new();

    // Tài khoản đang đăng nhập, dùng chung cho cả chương trình
    public static TaiKhoan? NguoiDungHienTai { get; private set; }

    public TaiKhoan DangNhap(string tenDangNhap, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            throw new ArgumentException("Vui lòng nhập tên đăng nhập và mật khẩu.");

        string hash = MatKhauHelper.BamSHA256(matKhau);
        TaiKhoan? tk = _dal.DangNhap(tenDangNhap.Trim(), hash);
        if (tk == null)
            throw new ArgumentException("Sai tên đăng nhập hoặc mật khẩu.");
        if (!tk.TrangThai)
            throw new ArgumentException("Tài khoản đã bị khóa, vui lòng liên hệ quản lý.");

        NguoiDungHienTai = tk;
        return tk;
    }

    public static void DangXuat() => NguoiDungHienTai = null;

    public void DoiMatKhau(string matKhauCu, string matKhauMoi, string nhapLai)
    {
        if (NguoiDungHienTai == null)
            throw new InvalidOperationException("Bạn chưa đăng nhập.");
        if (string.IsNullOrEmpty(matKhauCu))
            throw new ArgumentException("Vui lòng nhập mật khẩu cũ.");
        KiemTraMatKhauMoi(matKhauMoi, nhapLai);
        if (matKhauMoi == matKhauCu)
            throw new ArgumentException("Mật khẩu mới phải khác mật khẩu cũ.");

        _dal.DoiMatKhau(NguoiDungHienTai.TenDangNhap,
            MatKhauHelper.BamSHA256(matKhauCu),
            MatKhauHelper.BamSHA256(matKhauMoi));
    }

    public DataTable LayTatCa() => _dal.LayTatCa();

    public DataTable TimKiem(string? tuKhoa)
    {
        if (string.IsNullOrWhiteSpace(tuKhoa))
            return _dal.LayTatCa();
        return _dal.TimKiem(tuKhoa.Trim());
    }

    public void Them(TaiKhoan tk, string matKhau, string nhapLai)
    {
        tk.TenDangNhap = tk.TenDangNhap.Trim();
        KiemTra(tk);
        KiemTraMatKhauMoi(matKhau, nhapLai);
        tk.MatKhauHash = MatKhauHelper.BamSHA256(matKhau);
        _dal.Them(tk);
    }

    public void Sua(TaiKhoan tk)
    {
        KiemTraTenDangNhap(tk.TenDangNhap);
        // Không cho tự khóa hoặc tự hạ quyền chính mình
        if (NguoiDungHienTai != null && tk.TenDangNhap == NguoiDungHienTai.TenDangNhap
            && (!tk.TrangThai || tk.VaiTro != NguoiDungHienTai.VaiTro))
            throw new ArgumentException("Không thể khóa hoặc đổi quyền tài khoản đang đăng nhập.");
        _dal.Sua(tk);
    }

    public void DatLaiMatKhau(string tenDangNhap, string matKhauMoi, string nhapLai)
    {
        KiemTraTenDangNhap(tenDangNhap);
        KiemTraMatKhauMoi(matKhauMoi, nhapLai);
        _dal.DatLaiMatKhau(tenDangNhap, MatKhauHelper.BamSHA256(matKhauMoi));
    }

    public void Xoa(string tenDangNhap)
    {
        KiemTraTenDangNhap(tenDangNhap);
        if (NguoiDungHienTai != null && tenDangNhap == NguoiDungHienTai.TenDangNhap)
            throw new ArgumentException("Không thể xóa tài khoản đang đăng nhập.");
        _dal.Xoa(tenDangNhap);
    }

    private static void KiemTraTenDangNhap(string? tenDangNhap)
    {
        if (string.IsNullOrWhiteSpace(tenDangNhap))
            throw new ArgumentException("Vui lòng chọn tài khoản cần thao tác.");
    }

    private static void KiemTraMatKhauMoi(string matKhau, string nhapLai)
    {
        if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6)
            throw new ArgumentException("Mật khẩu phải có ít nhất 6 ký tự.");
        if (matKhau != nhapLai)
            throw new ArgumentException("Mật khẩu nhập lại không khớp.");
    }
}