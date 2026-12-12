USE QLKhachSan;
GO
/* =====================================================================
   STORED PROCEDURE DANH MỤC: LoaiPhong, DichVu, Phong, KhachHang, NhanVien, TaiKhoan
   Thứ tự chạy: tao-csdl -> du-lieu-mau -> sp-danh-muc -> sp-nghiep-vu -> sp-thong-ke
                -> du-lieu-giao-dich (tùy chọn, để thống kê có số liệu)
   ===================================================================== */

/* =====================================================================
   LOẠI PHÒNG
   ===================================================================== */
-- 1. Lấy tất cả
CREATE OR ALTER PROCEDURE sp_LoaiPhong_LayTatCa
AS
BEGIN
    SELECT MaLoai, TenLoai, SoNguoiToiDa, GiaTheoDem, MoTa
    FROM LoaiPhong
    ORDER BY MaLoai;
END
GO

-- 2. Tìm kiếm theo từ khóa (tên hoặc mô tả)
CREATE OR ALTER PROCEDURE sp_LoaiPhong_TimKiem
    @TuKhoa NVARCHAR(50)
AS
BEGIN
    SELECT MaLoai, TenLoai, SoNguoiToiDa, GiaTheoDem, MoTa
    FROM LoaiPhong
    WHERE TenLoai LIKE N'%' + @TuKhoa + N'%'
       OR MoTa    LIKE N'%' + @TuKhoa + N'%'
    ORDER BY MaLoai;
END
GO

-- 3. Thêm
CREATE OR ALTER PROCEDURE sp_LoaiPhong_Them
    @TenLoai NVARCHAR(50), @SoNguoiToiDa INT,
    @GiaTheoDem DECIMAL(18,0), @MoTa NVARCHAR(255) = NULL
AS
BEGIN
    IF EXISTS (SELECT 1 FROM LoaiPhong WHERE TenLoai = @TenLoai)
        THROW 50001, N'Tên loại phòng đã tồn tại.', 1;

    INSERT INTO LoaiPhong (TenLoai, SoNguoiToiDa, GiaTheoDem, MoTa)
    VALUES (@TenLoai, @SoNguoiToiDa, @GiaTheoDem, @MoTa);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS MaLoai;   -- trả về mã vừa tạo
END
GO

-- 4. Sửa
CREATE OR ALTER PROCEDURE sp_LoaiPhong_Sua
    @MaLoai INT, @TenLoai NVARCHAR(50), @SoNguoiToiDa INT,
    @GiaTheoDem DECIMAL(18,0), @MoTa NVARCHAR(255) = NULL
AS
BEGIN
    IF EXISTS (SELECT 1 FROM LoaiPhong WHERE TenLoai = @TenLoai AND MaLoai <> @MaLoai)
        THROW 50001, N'Tên loại phòng đã tồn tại.', 1;

    UPDATE LoaiPhong
    SET TenLoai = @TenLoai, SoNguoiToiDa = @SoNguoiToiDa,
        GiaTheoDem = @GiaTheoDem, MoTa = @MoTa
    WHERE MaLoai = @MaLoai;
END
GO

-- 5. Xóa (chặn nếu còn phòng thuộc loại này)
CREATE OR ALTER PROCEDURE sp_LoaiPhong_Xoa
    @MaLoai INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Phong WHERE MaLoai = @MaLoai)
        THROW 50002, N'Không thể xóa: vẫn còn phòng thuộc loại này.', 1;

    DELETE FROM LoaiPhong WHERE MaLoai = @MaLoai;
END
GO

/* =====================================================================
   DỊCH VỤ
   ===================================================================== */
CREATE OR ALTER PROCEDURE sp_DichVu_LayTatCa
AS
BEGIN
    SELECT MaDV, TenDV, DonViTinh, DonGia
    FROM DichVu
    ORDER BY MaDV;
END
GO

CREATE OR ALTER PROCEDURE sp_DichVu_TimKiem
    @TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT MaDV, TenDV, DonViTinh, DonGia
    FROM DichVu
    WHERE TenDV LIKE N'%' + @TuKhoa + N'%'
    ORDER BY MaDV;
END
GO

CREATE OR ALTER PROCEDURE sp_DichVu_Them
    @TenDV NVARCHAR(100), @DonViTinh NVARCHAR(20), @DonGia DECIMAL(18,0)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM DichVu WHERE TenDV = @TenDV)
        THROW 50001, N'Tên dịch vụ đã tồn tại.', 1;

    INSERT INTO DichVu (TenDV, DonViTinh, DonGia)
    VALUES (@TenDV, @DonViTinh, @DonGia);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS MaDV;
END
GO

CREATE OR ALTER PROCEDURE sp_DichVu_Sua
    @MaDV INT, @TenDV NVARCHAR(100), @DonViTinh NVARCHAR(20), @DonGia DECIMAL(18,0)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM DichVu WHERE TenDV = @TenDV AND MaDV <> @MaDV)
        THROW 50001, N'Tên dịch vụ đã tồn tại.', 1;

    UPDATE DichVu
    SET TenDV = @TenDV, DonViTinh = @DonViTinh, DonGia = @DonGia
    WHERE MaDV = @MaDV;
END
GO

CREATE OR ALTER PROCEDURE sp_DichVu_Xoa
    @MaDV INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM SuDungDichVu WHERE MaDV = @MaDV)
        THROW 50002, N'Không thể xóa: dịch vụ này đã có khách sử dụng.', 1;

    DELETE FROM DichVu WHERE MaDV = @MaDV;
END
GO

/* =====================================================================
   PHÒNG
   ===================================================================== */
CREATE OR ALTER PROCEDURE sp_Phong_LayTatCa
AS
BEGIN
    SELECT p.MaPhong, p.SoPhong, p.Tang, p.TrangThai, p.GhiChu,
           p.MaLoai, lp.TenLoai, lp.GiaTheoDem, lp.SoNguoiToiDa
    FROM Phong p
    JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai
    ORDER BY p.SoPhong;
END
GO

-- Tham số nào để NULL thì bỏ qua điều kiện đó
CREATE OR ALTER PROCEDURE sp_Phong_TimKiem
    @TuKhoa    NVARCHAR(50) = NULL,   -- số phòng
    @Tang      INT          = NULL,
    @MaLoai    INT          = NULL,
    @TrangThai NVARCHAR(20) = NULL
AS
BEGIN
    SELECT p.MaPhong, p.SoPhong, p.Tang, p.TrangThai, p.GhiChu,
           p.MaLoai, lp.TenLoai, lp.GiaTheoDem, lp.SoNguoiToiDa
    FROM Phong p
    JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai
    WHERE (@TuKhoa    IS NULL OR p.SoPhong LIKE '%' + @TuKhoa + '%')
      AND (@Tang      IS NULL OR p.Tang = @Tang)
      AND (@MaLoai    IS NULL OR p.MaLoai = @MaLoai)
      AND (@TrangThai IS NULL OR p.TrangThai = @TrangThai)
    ORDER BY p.SoPhong;
END
GO

CREATE OR ALTER PROCEDURE sp_Phong_Them
    @SoPhong VARCHAR(10), @Tang INT, @MaLoai INT, @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Phong WHERE SoPhong = @SoPhong)
        THROW 50001, N'Số phòng đã tồn tại.', 1;

    INSERT INTO Phong (SoPhong, Tang, MaLoai, GhiChu)
    VALUES (@SoPhong, @Tang, @MaLoai, @GhiChu);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS MaPhong;
END
GO

CREATE OR ALTER PROCEDURE sp_Phong_Sua
    @MaPhong INT, @SoPhong VARCHAR(10), @Tang INT, @MaLoai INT,
    @TrangThai NVARCHAR(20), @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Phong WHERE SoPhong = @SoPhong AND MaPhong <> @MaPhong)
        THROW 50001, N'Số phòng đã tồn tại.', 1;

    -- Trạng thái "Đang ở" chỉ do chức năng nhận phòng / trả phòng thay đổi
    DECLARE @TrangThaiCu NVARCHAR(20) = (SELECT TrangThai FROM Phong WHERE MaPhong = @MaPhong);
    IF @TrangThaiCu = N'Đang ở' AND @TrangThai <> N'Đang ở'
        THROW 50003, N'Phòng đang có khách, hãy làm thủ tục trả phòng.', 1;
    IF @TrangThaiCu <> N'Đang ở' AND @TrangThai = N'Đang ở'
        THROW 50003, N'Chỉ được chuyển sang "Đang ở" qua chức năng nhận phòng.', 1;

    UPDATE Phong
    SET SoPhong = @SoPhong, Tang = @Tang, MaLoai = @MaLoai,
        TrangThai = @TrangThai, GhiChu = @GhiChu
    WHERE MaPhong = @MaPhong;
END
GO

CREATE OR ALTER PROCEDURE sp_Phong_Xoa
    @MaPhong INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM ChiTietDatPhong WHERE MaPhong = @MaPhong)
        THROW 50002, N'Không thể xóa: phòng đã có lịch sử đặt phòng.', 1;

    DELETE FROM Phong WHERE MaPhong = @MaPhong;
END
GO

-- Dùng ở sơ đồ phòng: dọn xong -> Trống, Trống -> Bảo trì...
CREATE OR ALTER PROCEDURE sp_Phong_CapNhatTrangThai
    @MaPhong INT, @TrangThai NVARCHAR(20)
AS
BEGIN
    IF @TrangThai = N'Đang ở'
        THROW 50003, N'Chỉ được chuyển sang "Đang ở" qua chức năng nhận phòng.', 1;
    IF EXISTS (SELECT 1 FROM Phong WHERE MaPhong = @MaPhong AND TrangThai = N'Đang ở')
        THROW 50003, N'Phòng đang có khách, hãy làm thủ tục trả phòng.', 1;

    UPDATE Phong SET TrangThai = @TrangThai WHERE MaPhong = @MaPhong;
END
GO

/* =====================================================================
   KHÁCH HÀNG
   ===================================================================== */
CREATE OR ALTER PROCEDURE sp_KhachHang_LayTatCa
AS
BEGIN
    SELECT MaKH, HoTen, GioiTinh, CCCD, SDT, Email, DiaChi, QuocTich
    FROM KhachHang
    ORDER BY MaKH;
END
GO

CREATE OR ALTER PROCEDURE sp_KhachHang_TimKiem
    @TuKhoa NVARCHAR(100)          -- tìm theo tên, CCCD hoặc SĐT
AS
BEGIN
    SELECT MaKH, HoTen, GioiTinh, CCCD, SDT, Email, DiaChi, QuocTich
    FROM KhachHang
    WHERE HoTen LIKE N'%' + @TuKhoa + N'%'
       OR CCCD  LIKE '%' + @TuKhoa + '%'
       OR SDT   LIKE '%' + @TuKhoa + '%'
    ORDER BY MaKH;
END
GO

CREATE OR ALTER PROCEDURE sp_KhachHang_Them
    @HoTen NVARCHAR(100), @GioiTinh NVARCHAR(5), @CCCD VARCHAR(20), @SDT VARCHAR(15),
    @Email VARCHAR(100) = NULL, @DiaChi NVARCHAR(255) = NULL,
    @QuocTich NVARCHAR(50) = N'Việt Nam'
AS
BEGIN
    IF EXISTS (SELECT 1 FROM KhachHang WHERE CCCD = @CCCD)
        THROW 50001, N'CCCD/Hộ chiếu này đã có trong hệ thống.', 1;

    INSERT INTO KhachHang (HoTen, GioiTinh, CCCD, SDT, Email, DiaChi, QuocTich)
    VALUES (@HoTen, @GioiTinh, @CCCD, @SDT, @Email, @DiaChi, @QuocTich);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS MaKH;
END
GO

CREATE OR ALTER PROCEDURE sp_KhachHang_Sua
    @MaKH INT, @HoTen NVARCHAR(100), @GioiTinh NVARCHAR(5), @CCCD VARCHAR(20), @SDT VARCHAR(15),
    @Email VARCHAR(100) = NULL, @DiaChi NVARCHAR(255) = NULL,
    @QuocTich NVARCHAR(50) = N'Việt Nam'
AS
BEGIN
    IF EXISTS (SELECT 1 FROM KhachHang WHERE CCCD = @CCCD AND MaKH <> @MaKH)
        THROW 50001, N'CCCD/Hộ chiếu này đã có trong hệ thống.', 1;

    UPDATE KhachHang
    SET HoTen = @HoTen, GioiTinh = @GioiTinh, CCCD = @CCCD, SDT = @SDT,
        Email = @Email, DiaChi = @DiaChi, QuocTich = @QuocTich
    WHERE MaKH = @MaKH;
END
GO

CREATE OR ALTER PROCEDURE sp_KhachHang_Xoa
    @MaKH INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM DatPhong WHERE MaKH = @MaKH)
        THROW 50002, N'Không thể xóa: khách hàng đã có lịch sử đặt phòng.', 1;

    DELETE FROM KhachHang WHERE MaKH = @MaKH;
END
GO

-- Lịch sử lưu trú của 1 khách
CREATE OR ALTER PROCEDURE sp_KhachHang_LichSu
    @MaKH INT
AS
BEGIN
    SELECT dp.MaDP, dp.NgayDat, p.SoPhong, lp.TenLoai,
           ct.NgayNhanThucTe, ct.NgayTraThucTe, dp.TrangThai, hd.TongTien
    FROM DatPhong dp
    JOIN ChiTietDatPhong ct ON ct.MaDP = dp.MaDP
    JOIN Phong p            ON p.MaPhong = ct.MaPhong
    JOIN LoaiPhong lp       ON lp.MaLoai = p.MaLoai
    LEFT JOIN HoaDon hd     ON hd.MaDP = dp.MaDP
    WHERE dp.MaKH = @MaKH
    ORDER BY dp.NgayDat DESC;
END
GO

/* =====================================================================
   NHÂN VIÊN
   ===================================================================== */
CREATE OR ALTER PROCEDURE sp_NhanVien_LayTatCa
AS
BEGIN
    SELECT nv.MaNV, nv.HoTen, nv.GioiTinh, nv.NgaySinh, nv.CCCD, nv.SDT, nv.ChucVu,
           tk.TenDangNhap                       -- NULL nếu chưa có tài khoản
    FROM NhanVien nv
    LEFT JOIN TaiKhoan tk ON tk.MaNV = nv.MaNV
    ORDER BY nv.MaNV;
END
GO

CREATE OR ALTER PROCEDURE sp_NhanVien_TimKiem
    @TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT nv.MaNV, nv.HoTen, nv.GioiTinh, nv.NgaySinh, nv.CCCD, nv.SDT, nv.ChucVu,
           tk.TenDangNhap
    FROM NhanVien nv
    LEFT JOIN TaiKhoan tk ON tk.MaNV = nv.MaNV
    WHERE nv.HoTen  LIKE N'%' + @TuKhoa + N'%'
       OR nv.CCCD   LIKE '%' + @TuKhoa + '%'
       OR nv.SDT    LIKE '%' + @TuKhoa + '%'
       OR nv.ChucVu LIKE N'%' + @TuKhoa + N'%'
    ORDER BY nv.MaNV;
END
GO

CREATE OR ALTER PROCEDURE sp_NhanVien_Them
    @HoTen NVARCHAR(100), @GioiTinh NVARCHAR(5), @NgaySinh DATE = NULL,
    @CCCD VARCHAR(12), @SDT VARCHAR(10), @ChucVu NVARCHAR(50)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM NhanVien WHERE CCCD = @CCCD)
        THROW 50001, N'CCCD này đã có trong hệ thống.', 1;

    INSERT INTO NhanVien (HoTen, GioiTinh, NgaySinh, CCCD, SDT, ChucVu)
    VALUES (@HoTen, @GioiTinh, @NgaySinh, @CCCD, @SDT, @ChucVu);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS MaNV;
END
GO

CREATE OR ALTER PROCEDURE sp_NhanVien_Sua
    @MaNV INT, @HoTen NVARCHAR(100), @GioiTinh NVARCHAR(5), @NgaySinh DATE = NULL,
    @CCCD VARCHAR(12), @SDT VARCHAR(10), @ChucVu NVARCHAR(50)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM NhanVien WHERE CCCD = @CCCD AND MaNV <> @MaNV)
        THROW 50001, N'CCCD này đã có trong hệ thống.', 1;

    UPDATE NhanVien
    SET HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh,
        CCCD = @CCCD, SDT = @SDT, ChucVu = @ChucVu
    WHERE MaNV = @MaNV;
END
GO

CREATE OR ALTER PROCEDURE sp_NhanVien_Xoa
    @MaNV INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM TaiKhoan WHERE MaNV = @MaNV)
        THROW 50002, N'Không thể xóa: nhân viên đang có tài khoản, hãy xóa tài khoản trước.', 1;
    IF EXISTS (SELECT 1 FROM DatPhong WHERE MaNV = @MaNV)
       OR EXISTS (SELECT 1 FROM HoaDon WHERE MaNV = @MaNV)
        THROW 50002, N'Không thể xóa: nhân viên đã lập phiếu đặt phòng hoặc hóa đơn.', 1;

    DELETE FROM NhanVien WHERE MaNV = @MaNV;
END
GO

/* =====================================================================
   TÀI KHOẢN (mật khẩu luôn được C# băm SHA-256 trước khi gửi xuống)
   ===================================================================== */
CREATE OR ALTER PROCEDURE sp_TaiKhoan_LayTatCa
AS
BEGIN
    SELECT tk.TenDangNhap, tk.VaiTro, tk.TrangThai, tk.MaNV, nv.HoTen
    FROM TaiKhoan tk
    JOIN NhanVien nv ON nv.MaNV = tk.MaNV
    ORDER BY tk.VaiTro, tk.TenDangNhap;
END
GO

CREATE OR ALTER PROCEDURE sp_TaiKhoan_TimKiem
    @TuKhoa NVARCHAR(100)
AS
BEGIN
    SELECT tk.TenDangNhap, tk.VaiTro, tk.TrangThai, tk.MaNV, nv.HoTen
    FROM TaiKhoan tk
    JOIN NhanVien nv ON nv.MaNV = tk.MaNV
    WHERE tk.TenDangNhap LIKE '%' + @TuKhoa + '%'
       OR nv.HoTen       LIKE N'%' + @TuKhoa + N'%'
    ORDER BY tk.TenDangNhap;
END
GO

CREATE OR ALTER PROCEDURE sp_TaiKhoan_Them
    @TenDangNhap VARCHAR(50), @MatKhauHash VARCHAR(64), @VaiTro NVARCHAR(20), @MaNV INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap)
        THROW 50001, N'Tên đăng nhập đã tồn tại.', 1;
    IF EXISTS (SELECT 1 FROM TaiKhoan WHERE MaNV = @MaNV)
        THROW 50001, N'Nhân viên này đã có tài khoản.', 1;

    INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, VaiTro, MaNV)
    VALUES (@TenDangNhap, @MatKhauHash, @VaiTro, @MaNV);
END
GO

-- Sửa vai trò / khóa - mở khóa (TrangThai: 1 hoạt động, 0 khóa)
CREATE OR ALTER PROCEDURE sp_TaiKhoan_Sua
    @TenDangNhap VARCHAR(50), @VaiTro NVARCHAR(20), @TrangThai BIT
AS
BEGIN
    -- Không để hệ thống mất Admin cuối cùng đang hoạt động
    IF EXISTS (SELECT 1 FROM TaiKhoan
               WHERE TenDangNhap = @TenDangNhap AND VaiTro = N'Admin' AND TrangThai = 1)
       AND (@VaiTro <> N'Admin' OR @TrangThai = 0)
       AND (SELECT COUNT(*) FROM TaiKhoan WHERE VaiTro = N'Admin' AND TrangThai = 1) = 1
        THROW 50004, N'Phải còn ít nhất 1 tài khoản Admin đang hoạt động.', 1;

    UPDATE TaiKhoan
    SET VaiTro = @VaiTro, TrangThai = @TrangThai
    WHERE TenDangNhap = @TenDangNhap;
END
GO

CREATE OR ALTER PROCEDURE sp_TaiKhoan_DatLaiMatKhau
    @TenDangNhap VARCHAR(50), @MatKhauHash VARCHAR(64)
AS
BEGIN
    UPDATE TaiKhoan SET MatKhauHash = @MatKhauHash
    WHERE TenDangNhap = @TenDangNhap;
END
GO

CREATE OR ALTER PROCEDURE sp_TaiKhoan_Xoa
    @TenDangNhap VARCHAR(50)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM TaiKhoan
               WHERE TenDangNhap = @TenDangNhap AND VaiTro = N'Admin' AND TrangThai = 1)
       AND (SELECT COUNT(*) FROM TaiKhoan WHERE VaiTro = N'Admin' AND TrangThai = 1) = 1
        THROW 50004, N'Phải còn ít nhất 1 tài khoản Admin đang hoạt động.', 1;

    DELETE FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap;
END
GO

-- Đăng nhập: trả về 1 dòng nếu đúng; C# kiểm tra thêm TrangThai để báo "tài khoản bị khóa"
CREATE OR ALTER PROCEDURE sp_TaiKhoan_DangNhap
    @TenDangNhap VARCHAR(50), @MatKhauHash VARCHAR(64)
AS
BEGIN
    SELECT tk.TenDangNhap, tk.VaiTro, tk.TrangThai, tk.MaNV, nv.HoTen
    FROM TaiKhoan tk
    JOIN NhanVien nv ON nv.MaNV = tk.MaNV
    WHERE tk.TenDangNhap = @TenDangNhap
      AND tk.MatKhauHash = @MatKhauHash;
END
GO

CREATE OR ALTER PROCEDURE sp_TaiKhoan_DoiMatKhau
    @TenDangNhap VARCHAR(50), @MatKhauCuHash VARCHAR(64), @MatKhauMoiHash VARCHAR(64)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM TaiKhoan
                   WHERE TenDangNhap = @TenDangNhap AND MatKhauHash = @MatKhauCuHash)
        THROW 50005, N'Mật khẩu cũ không đúng.', 1;

    UPDATE TaiKhoan SET MatKhauHash = @MatKhauMoiHash
    WHERE TenDangNhap = @TenDangNhap;
END
GO
