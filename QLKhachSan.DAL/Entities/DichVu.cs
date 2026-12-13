namespace QLKhachSan.DAL.Entities;

public class TaiKhoan : BaseEntity
{
    public string TenDangNhap { get; set; } = "";
    public string MatKhauHash { get; set; } = "";
    public string VaiTro { get; set; } = "Lễ tân";
    public string TrangThai { get; set; } = true;
    public int MaNV { get; set; }
    public string HoTen { get; set; } = "";

    public bool LaAdmin => VaiTro == "Admin";

    public override string? KiemTraHopLe()
    {
        if (string.IsNullOrWhiteSpace(TenDangNhap))
            return "Tên đăng nhập không được để trống.";
        if (TenDangNhap.Contains(' ')) 
            return "Tên đăng nhập không được chứa dấu cách.";
        if (VaiTro != "Admin" && VaiTro != "Lễ tân")
            return "Vai trò không hợp lệ.";
        if (MaNV <= 0)
            return "Chưa chọn nhân viên.";
        return null;
    }
}