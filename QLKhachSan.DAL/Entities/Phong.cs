namespace QLKhachSan.DAL.Entities;

public abstract class Phong : BaseEntity
{
    public int MaPhong { get; set; }
    public string SoPhong { get; set; } = "";
    public int Tang { get; set; }
    public string TrangThai { get; set; } = "Trống";
    public string? GhiChu { get; set; }
    public int MaLoai { get; set; }

    public static readonly string[] CacTrangThai = { "Trống", "Đã đặt", "Đang ở", "Đang dọn", "Bảo trì" };

    public override string? KiemTraHopLe()
    {
        if (string.IsNullOrWhiteSpace(SoPhong))
            return "Số phòng không được để trống.";
        if (Tang <= 0)
            return "Tầng phải lớn hơn 0.";
        if (MaLoai <= 0)
            return "Chưa chọn loại phòng.";
        if (!CacTrangThai.Contains(TrangThai))
            return "Trạng thái không hợp lệ.";
        return null;
    }
}