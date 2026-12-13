namespace QLKhachSan.DAL.Entities;

    public abstract class Nguoi : BaseEntity
{
    public string HoTen { get; set; } = "";
    public string GioiTinh { get; set; } = "Nam";
    public string CCCD { get; set; } = "";
    public string SDT { get; set; } = "";

    public override string? KiemTraHopLe()
    {
        if (string.IsNullOrWhiteSpace(HoTen))
            return "Họ tên không được để trống.";
        if (GioiTinh != "Nam" && GioiTinh != "Nữ")
            return "Giới tính phài là Nam hoặc Nữ.";
        if (string.IsNullOrWhiteSpace(CCCD))
            return "CCCD không được để trống.";
        if (string.IsNullOrWhiteSpace(SDT))
            return "SĐT không được để trống.";
        return null;
    }
}
