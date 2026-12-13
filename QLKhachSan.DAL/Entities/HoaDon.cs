namespace QLKhachSan.DAL.Entities;

public abstract class HoaDon : BaseEntity
{
    public int MaHD { get; set; }
    public int MaDP { get; set; }
    public int MaNV { get; set; }
    public DateTime NgayLap { get; set; }
    public decimal TienPhong { get; set; }
    public decimal TienDichVu { get; set; }
    public decimal GiamGia { get; set; }
    public decimal TongTien { get; set; }
    public string PhuongThucTT { get; set; } = "Tiền mặt";

    public static readonly string[] CacPhuongThuc = { "Tiền mặt", "Chuyển khoản", "Thẻ tín dụng" };

    public override string? KiemTraHopLe()
    {
        if (MaDP <= 0)
            return "Chưa chọn phiếu đặt phòng.";
        if (GiamGia < 0)
            return "Giảm giá không được âm.";
        if (!CacPhuongThuc.Contains(PhuongThucTT))
            return "Phương thức thanh toán không hợp lệ.";
        return null;
    }
}