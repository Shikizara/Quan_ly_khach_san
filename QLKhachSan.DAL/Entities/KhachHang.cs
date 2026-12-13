namespace QLKhachSan.DAL.Entities;

public class KhachHang : Nguoi
{
    public int MaKH { get; set; }
    public string? Email { get; set; }
    public string? DiaChi { get; set; } 
    public string QuocTich { get; set; } = "Việt Nam";
    public override string? KiemTraHopLe()
    {
        var loi = base.KiemTraHopLe();
        if (loi != null)
            return loi;
        if (CCCD.Length >20)
            return "CCCD không được vượt quá 20 ký tự.";
        return null;
    }
}