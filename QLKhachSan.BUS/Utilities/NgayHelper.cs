namespace QLKhachSan.BUS.Utilities;

public static class NgayHelper
{
    // Số đêm giữa 2 ngày, tối thiểu 1 đêm (ở trong ngày vẫn tính 1 đêm)
    public static int TinhSoDem(DateTime ngayNhan, DateTime ngayTra)
    {
        int soDem = (ngayTra.Date - ngayNhan.Date).Days;
        return soDem < 1 ? 1 : soDem;
    }
}