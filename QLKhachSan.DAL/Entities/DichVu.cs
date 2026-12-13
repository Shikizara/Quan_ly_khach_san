namespace QLKhachSan.DAL.Entities;

public class DichVu : BaseEntity
{
    public int MaDV { get; set; }
    public string TenDV { get; set; } = "";
    public string DonViTinh { get; set; } = "";
    public decimal DonGia { get; set; }

    public override string? KiemTraHopLe()
    {
        if (string.IsNullOrWhiteSpace(TenDV)) return "Tên dịch vụ không được để trống.";
        if (string.IsNullOrWhiteSpace(DonViTinh)) return "Đơn vị tính không được để trống.";
        if (DonGia < 0) return "Đơn giá không được âm.";
        return null;
    }
}