namespace QLKhachSan.DAL.Entities;

public class TaiKhoan : BaseEntity
{
    public string TenDangNhap { get; set; } = "";
    public string MatKhauHush { get; set; } = "";
    public string VaiTro { get; set; } = "Lễ tân";
    public bool TrangThai { get; set; } = true;
    public int MaNV { get; set; }
    public string HoTen { get; set; } = "";

    public bool LaAdmin => VaiTro == "Admin";
    public override string? KiemTraHopLe()
    {
        if (string.IsNullOrWhiteSpace(TenDangNhap))
            return "Tên đăng nhập không được để trống.";
        if (TenDangNhap.Contains(' '))
            return "Tên đăng nhập không được có dấu cách.";
        if (MaNV <= 0)
            return "Chưa chọn nhân viên.";
        if (string.IsNullOrWhiteSpace(HoTen))
            return "Họ tên không được để trống.";
        return null;
    }
}