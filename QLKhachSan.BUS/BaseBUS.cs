using QLKhachSan.DAL.Entities;

namespace QLKhachSan.BUS;

public abstract class BaseBUS
{
    // Kiểm tra dữ liệu của thực thể; sai thì ném lỗi kèm thông báo tiếng Việt
    protected static void KiemTra(BaseEntity entity)
    {
        string? loi = entity.KiemTraHopLe();
        if (loi != null)
            throw new ArgumentException(loi);
    }

    // Kiểm tra mã khi sửa/xóa
    protected static void KiemTraMa(int ma, string tenDoiTuong)
    {
        if (ma <= 0)
            throw new ArgumentException($"Vui lòng chọn {tenDoiTuong} cần thao tác.");
    }
}