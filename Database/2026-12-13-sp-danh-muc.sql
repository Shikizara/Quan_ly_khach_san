USE QLKhachSan;
GO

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