namespace QLKhachSan.DAL.Entities;

public class  DatPhong : BaseEntity
{
    public int MaDP { get; set; }
    public int MaKH { get; set; }
    public int MaNV { get; set; }
    public DateTime NgayNhanDuKien { get; set; } = DateTime.Today;
    public DateTime NgayTraDuKien { get; set; } = DateTime.Today.AddDays(1);
    public decimal TienCoc { get; set; } 
    public string TrangThai { get; set; } = "Đã đặt";
    public List<int> DanhSachMaPhong { get; set; } = new();

    public string ChuoiMaPhong => string.Join(",", DanhSachMaPhong);

    public override string? KiemTraHopLe()
    {
        if (MaKH <= 0)
            return "Chưa chọn khách hàng.";
        if (DanhSachMaPhong.Count == 0)
            return "Chưa chọn phòng nào.";
        if (NgayTraDuKien.Date <= NgayNhanDuKien.Date)
            return "Ngày trả phải sau ngày nhận.";
        if (TienCoc < 0)
            return "Tiền cọc không được âm.";
        return null;
    }
}