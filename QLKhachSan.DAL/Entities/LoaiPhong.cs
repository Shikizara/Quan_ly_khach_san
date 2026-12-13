namespace QLKhachSan.DAL.Entities;

public class LoaiPhong : BaseEntity
{
    public int MaLoai { get; set; }
    public string TenLoai { get; set; } = "";
    public int SoNguoiToiDa { get; set; }
    public decimal GiaTheoDem { get; set; }
    public string? MoTa { get; set; }
    public override string? KiemTraHopLe()
    {
        if (string.IsNullOrWhiteSpace(TenLoai))
            return "Tên loại phòng không được để trống.";
        if (SoNguoiToiDa <= 0)
            return "Số người tối đa phải lớn hơn 0.";
        if (GiaTheoDem < 0)
            return "Giá theo đêm không được âm.";
        return null;
    }
}