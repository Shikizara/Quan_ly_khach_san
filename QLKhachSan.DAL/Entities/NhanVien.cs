namespace QLKhachSan.DAL.Entities;

public class NhanVien : Nguoi
{
    public int MaNV { get; set; }
    public DateTime? NgaySinh { get; set; }
    public string ChucVu { get; set; } = "";

    public override string? KiemTraHopLe()
    {
        var loi = base.KiemTraHopLe();
        if (loi != null)
            return loi;
        if (CCCD.Length !=12)
            return "CCCD phải có đúng 12 số.";
        if (string.IsNullOrWhiteSpace(ChucVu))
            return "Chức vụ không được để trống.";
        return null;
    }
}