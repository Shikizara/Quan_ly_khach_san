USE QLKhachSan;
GO
/* =====================================================================
   STORED PROCEDURE NGHIỆP VỤ: đặt phòng, nhận phòng, dịch vụ, trả phòng, hóa đơn
   Chạy SAU file 2026-12-13-sp-danh-muc.sql
   ===================================================================== */

-- Hàm dùng chung: phòng @MaPhong có bị phiếu đặt khác chiếm trong khoảng [@TuNgay, @DenNgay) không?
-- Trả về 1 = đã bị chiếm, 0 = còn trống. @BoQuaMaDP: bỏ qua chính phiếu đang xét (NULL = không bỏ qua)
CREATE OR ALTER FUNCTION fn_Phong_BiChiem
    (@MaPhong INT, @TuNgay DATE, @DenNgay DATE, @BoQuaMaDP INT)
RETURNS BIT
AS
BEGIN
    IF EXISTS (
        SELECT 1
        FROM ChiTietDatPhong ct
        JOIN DatPhong dp ON dp.MaDP = ct.MaDP
        WHERE ct.MaPhong = @MaPhong
          AND (@BoQuaMaDP IS NULL OR dp.MaDP <> @BoQuaMaDP)
          AND ct.NgayTraThucTe IS NULL                       -- chưa trả phòng
          AND dp.TrangThai IN (N'Đã đặt', N'Đã nhận')
          AND dp.NgayNhanDuKien < @DenNgay
          AND (dp.NgayTraDuKien > @TuNgay
               -- khách đang ở quá hạn dự kiến vẫn chiếm phòng tới khi trả
               OR dp.TrangThai = N'Đã nhận')
    )
        RETURN 1;
    RETURN 0;
END
GO

/* ---------------------------------------------------------------------
   1. Tìm phòng trống theo khoảng ngày (và loại phòng nếu có)
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_Phong_TimPhongTrong
    @TuNgay DATE, @DenNgay DATE, @MaLoai INT = NULL
AS
BEGIN
    IF @DenNgay <= @TuNgay
        THROW 50010, N'Ngày trả phải sau ngày nhận.', 1;

    SELECT p.MaPhong, p.SoPhong, p.Tang, lp.MaLoai, lp.TenLoai, lp.SoNguoiToiDa, lp.GiaTheoDem
    FROM Phong p
    JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai
    WHERE p.TrangThai <> N'Bảo trì'
      AND (@MaLoai IS NULL OR p.MaLoai = @MaLoai)
      AND dbo.fn_Phong_BiChiem(p.MaPhong, @TuNgay, @DenNgay, NULL) = 0
    ORDER BY p.SoPhong;
END
GO

/* ---------------------------------------------------------------------
   2. Sơ đồ phòng: mọi phòng + khách đang ở / đã đặt hôm nay (nếu có)
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_Phong_SoDo
AS
BEGIN
    SELECT p.MaPhong, p.SoPhong, p.Tang, p.TrangThai, lp.TenLoai, lp.GiaTheoDem,
           ht.MaDP, ht.TenKhach, ht.NgayNhanDuKien, ht.NgayTraDuKien
    FROM Phong p
    JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai
    OUTER APPLY (
        SELECT TOP 1 dp.MaDP, kh.HoTen AS TenKhach, dp.NgayNhanDuKien, dp.NgayTraDuKien
        FROM ChiTietDatPhong ct
        JOIN DatPhong dp  ON dp.MaDP = ct.MaDP
        JOIN KhachHang kh ON kh.MaKH = dp.MaKH
        WHERE ct.MaPhong = p.MaPhong
          AND ct.NgayTraThucTe IS NULL
          AND (dp.TrangThai = N'Đã nhận'
               OR (dp.TrangThai = N'Đã đặt' AND dp.NgayNhanDuKien <= CAST(GETDATE() AS DATE)))
        ORDER BY dp.NgayNhanDuKien
    ) ht
    ORDER BY p.Tang, p.SoPhong;
END
GO

-- Gọi khi mở sơ đồ phòng: phòng có khách đặt nhận HÔM NAY đang "Trống" -> "Đã đặt"
CREATE OR ALTER PROCEDURE sp_Phong_CapNhatTheoNgay
AS
BEGIN
    UPDATE p SET TrangThai = N'Đã đặt'
    FROM Phong p
    WHERE p.TrangThai = N'Trống'
      AND EXISTS (SELECT 1
                  FROM ChiTietDatPhong ct
                  JOIN DatPhong dp ON dp.MaDP = ct.MaDP
                  WHERE ct.MaPhong = p.MaPhong
                    AND dp.TrangThai = N'Đã đặt'
                    AND dp.NgayNhanDuKien <= CAST(GETDATE() AS DATE));
END
GO

/* ---------------------------------------------------------------------
   3. Đặt phòng (nhiều phòng trong 1 phiếu)
      @DanhSachPhong: chuỗi mã phòng cách nhau dấu phẩy, ví dụ '1,4,7'
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_DatPhong_Them
    @MaKH INT, @MaNV INT,
    @NgayNhanDuKien DATE, @NgayTraDuKien DATE,
    @TienCoc DECIMAL(18,0) = 0,
    @DanhSachPhong VARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;      -- có lỗi là hủy toàn bộ giao dịch

    IF @NgayNhanDuKien < CAST(GETDATE() AS DATE)
        THROW 50010, N'Ngày nhận không được ở trong quá khứ.', 1;
    IF @NgayTraDuKien <= @NgayNhanDuKien
        THROW 50010, N'Ngày trả phải sau ngày nhận.', 1;

    DECLARE @Phong TABLE (MaPhong INT PRIMARY KEY);
    INSERT INTO @Phong (MaPhong)
    SELECT DISTINCT CAST(LTRIM(RTRIM(value)) AS INT)
    FROM STRING_SPLIT(@DanhSachPhong, ',')
    WHERE LTRIM(RTRIM(value)) <> '';

    IF NOT EXISTS (SELECT 1 FROM @Phong)
        THROW 50011, N'Chưa chọn phòng nào.', 1;

    BEGIN TRY
        BEGIN TRAN;

        -- Khóa các phòng được chọn để 2 lễ tân không đặt trùng cùng lúc
        IF EXISTS (
            SELECT 1
            FROM Phong p WITH (UPDLOCK, HOLDLOCK)
            JOIN @Phong x ON x.MaPhong = p.MaPhong
            WHERE p.TrangThai = N'Bảo trì'
               OR dbo.fn_Phong_BiChiem(p.MaPhong, @NgayNhanDuKien, @NgayTraDuKien, NULL) = 1
        )
            THROW 50012, N'Có phòng đã được đặt hoặc đang bảo trì trong khoảng ngày này.', 1;

        IF (SELECT COUNT(*) FROM Phong p JOIN @Phong x ON x.MaPhong = p.MaPhong)
           <> (SELECT COUNT(*) FROM @Phong)
            THROW 50013, N'Có mã phòng không tồn tại.', 1;

        INSERT INTO DatPhong (NgayNhanDuKien, NgayTraDuKien, TienCoc, MaKH, MaNV)
        VALUES (@NgayNhanDuKien, @NgayTraDuKien, @TienCoc, @MaKH, @MaNV);

        DECLARE @MaDP INT = SCOPE_IDENTITY();

        -- Lưu giá/đêm tại thời điểm đặt
        INSERT INTO ChiTietDatPhong (MaDP, MaPhong, DonGia)
        SELECT @MaDP, p.MaPhong, lp.GiaTheoDem
        FROM Phong p
        JOIN @Phong x     ON x.MaPhong = p.MaPhong
        JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai;

        -- Nhận phòng ngay hôm nay thì phòng chuyển "Đã đặt"
        IF @NgayNhanDuKien = CAST(GETDATE() AS DATE)
            UPDATE Phong SET TrangThai = N'Đã đặt'
            WHERE MaPhong IN (SELECT MaPhong FROM @Phong) AND TrangThai = N'Trống';

        COMMIT;
        SELECT @MaDP AS MaDP;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

/* ---------------------------------------------------------------------
   4. Hủy đặt phòng (chỉ khi chưa nhận phòng)
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_DatPhong_Huy
    @MaDP INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM DatPhong WHERE MaDP = @MaDP AND TrangThai = N'Đã đặt')
        THROW 50020, N'Chỉ hủy được phiếu đang ở trạng thái "Đã đặt".', 1;

    BEGIN TRY
        BEGIN TRAN;
        UPDATE DatPhong SET TrangThai = N'Đã hủy' WHERE MaDP = @MaDP;

        UPDATE Phong SET TrangThai = N'Trống'
        WHERE TrangThai = N'Đã đặt'
          AND MaPhong IN (SELECT MaPhong FROM ChiTietDatPhong WHERE MaDP = @MaDP);
        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

/* ---------------------------------------------------------------------
   5. Danh sách và chi tiết phiếu đặt
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_DatPhong_LayDanhSach
    @TrangThai NVARCHAR(20)  = NULL,    -- NULL = tất cả
    @TuKhoa    NVARCHAR(100) = NULL     -- tên / CCCD / SĐT khách
AS
BEGIN
    SELECT dp.MaDP, dp.NgayDat, dp.NgayNhanDuKien, dp.NgayTraDuKien, dp.TienCoc, dp.TrangThai,
           kh.MaKH, kh.HoTen AS TenKhach, kh.CCCD, kh.SDT,
           nv.HoTen AS NhanVienLap,
           (SELECT STRING_AGG(p.SoPhong, ', ')
            FROM ChiTietDatPhong ct JOIN Phong p ON p.MaPhong = ct.MaPhong
            WHERE ct.MaDP = dp.MaDP) AS DanhSachPhong
    FROM DatPhong dp
    JOIN KhachHang kh ON kh.MaKH = dp.MaKH
    JOIN NhanVien nv  ON nv.MaNV = dp.MaNV
    WHERE (@TrangThai IS NULL OR dp.TrangThai = @TrangThai)
      AND (@TuKhoa IS NULL
           OR kh.HoTen LIKE N'%' + @TuKhoa + N'%'
           OR kh.CCCD  LIKE '%' + @TuKhoa + '%'
           OR kh.SDT   LIKE '%' + @TuKhoa + '%')
    ORDER BY dp.MaDP DESC;
END
GO

CREATE OR ALTER PROCEDURE sp_DatPhong_LayChiTiet
    @MaDP INT
AS
BEGIN
    SELECT ct.MaDP, ct.MaPhong, p.SoPhong, lp.TenLoai, ct.DonGia,
           ct.NgayNhanThucTe, ct.NgayTraThucTe
    FROM ChiTietDatPhong ct
    JOIN Phong p      ON p.MaPhong = ct.MaPhong
    JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai
    WHERE ct.MaDP = @MaDP
    ORDER BY p.SoPhong;
END
GO

/* ---------------------------------------------------------------------
   6. Nhận phòng từ phiếu đặt
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_NhanPhong
    @MaDP INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM DatPhong WHERE MaDP = @MaDP AND TrangThai = N'Đã đặt')
        THROW 50030, N'Phiếu không tồn tại hoặc không ở trạng thái "Đã đặt".', 1;

    IF EXISTS (SELECT 1 FROM DatPhong WHERE MaDP = @MaDP
               AND NgayNhanDuKien > CAST(GETDATE() AS DATE))
        THROW 50031, N'Chưa đến ngày nhận phòng của phiếu này.', 1;

    BEGIN TRY
        BEGIN TRAN;

        IF EXISTS (SELECT 1
                   FROM ChiTietDatPhong ct
                   JOIN Phong p WITH (UPDLOCK) ON p.MaPhong = ct.MaPhong
                   WHERE ct.MaDP = @MaDP AND p.TrangThai IN (N'Đang ở', N'Bảo trì', N'Đang dọn'))
            THROW 50032, N'Có phòng trong phiếu đang có khách, đang dọn hoặc bảo trì.', 1;

        UPDATE ChiTietDatPhong SET NgayNhanThucTe = GETDATE() WHERE MaDP = @MaDP;
        UPDATE DatPhong SET TrangThai = N'Đã nhận' WHERE MaDP = @MaDP;
        UPDATE Phong SET TrangThai = N'Đang ở'
        WHERE MaPhong IN (SELECT MaPhong FROM ChiTietDatPhong WHERE MaDP = @MaDP);

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

/* ---------------------------------------------------------------------
   7. Nhận phòng cho khách vãng lai (không đặt trước): tạo phiếu + nhận luôn
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_NhanPhong_VangLai
    @MaKH INT, @MaNV INT, @NgayTraDuKien DATE,
    @TienCoc DECIMAL(18,0) = 0,
    @DanhSachPhong VARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @HomNay DATE = CAST(GETDATE() AS DATE);
    IF @NgayTraDuKien <= @HomNay
        THROW 50010, N'Ngày trả phải sau hôm nay.', 1;

    DECLARE @Phong TABLE (MaPhong INT PRIMARY KEY);
    INSERT INTO @Phong (MaPhong)
    SELECT DISTINCT CAST(LTRIM(RTRIM(value)) AS INT)
    FROM STRING_SPLIT(@DanhSachPhong, ',')
    WHERE LTRIM(RTRIM(value)) <> '';

    IF NOT EXISTS (SELECT 1 FROM @Phong)
        THROW 50011, N'Chưa chọn phòng nào.', 1;

    BEGIN TRY
        BEGIN TRAN;

        IF EXISTS (
            SELECT 1
            FROM Phong p WITH (UPDLOCK, HOLDLOCK)
            JOIN @Phong x ON x.MaPhong = p.MaPhong
            WHERE p.TrangThai <> N'Trống'
               OR dbo.fn_Phong_BiChiem(p.MaPhong, @HomNay, @NgayTraDuKien, NULL) = 1
        )
            THROW 50012, N'Có phòng không trống hoặc đã có người đặt trong khoảng ngày này.', 1;

        INSERT INTO DatPhong (NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai, MaKH, MaNV)
        VALUES (@HomNay, @NgayTraDuKien, @TienCoc, N'Đã nhận', @MaKH, @MaNV);

        DECLARE @MaDP INT = SCOPE_IDENTITY();

        INSERT INTO ChiTietDatPhong (MaDP, MaPhong, NgayNhanThucTe, DonGia)
        SELECT @MaDP, p.MaPhong, GETDATE(), lp.GiaTheoDem
        FROM Phong p
        JOIN @Phong x     ON x.MaPhong = p.MaPhong
        JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai;

        UPDATE Phong SET TrangThai = N'Đang ở'
        WHERE MaPhong IN (SELECT MaPhong FROM @Phong);

        COMMIT;
        SELECT @MaDP AS MaDP;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

/* ---------------------------------------------------------------------
   8. Phòng đang có khách (dùng cho form dịch vụ và trả phòng)
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_Phong_LayPhongDangO
AS
BEGIN
    SELECT ct.MaDP, ct.MaPhong, p.SoPhong, lp.TenLoai, kh.HoTen AS TenKhach,
           ct.NgayNhanThucTe, dp.NgayTraDuKien
    FROM ChiTietDatPhong ct
    JOIN DatPhong dp  ON dp.MaDP = ct.MaDP
    JOIN KhachHang kh ON kh.MaKH = dp.MaKH
    JOIN Phong p      ON p.MaPhong = ct.MaPhong
    JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai
    WHERE dp.TrangThai = N'Đã nhận' AND ct.NgayTraThucTe IS NULL
    ORDER BY p.SoPhong;
END
GO

/* ---------------------------------------------------------------------
   9. Sử dụng dịch vụ
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_SuDungDichVu_Them
    @MaDP INT, @MaPhong INT, @MaDV INT, @SoLuong INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1
                   FROM ChiTietDatPhong ct
                   JOIN DatPhong dp ON dp.MaDP = ct.MaDP
                   WHERE ct.MaDP = @MaDP AND ct.MaPhong = @MaPhong
                     AND dp.TrangThai = N'Đã nhận' AND ct.NgayTraThucTe IS NULL)
        THROW 50040, N'Phòng này hiện không có khách đang ở.', 1;

    IF @SoLuong <= 0
        THROW 50041, N'Số lượng phải lớn hơn 0.', 1;

    -- Lưu đơn giá tại thời điểm dùng
    INSERT INTO SuDungDichVu (MaDP, MaPhong, MaDV, SoLuong, DonGia)
    SELECT @MaDP, @MaPhong, MaDV, @SoLuong, DonGia
    FROM DichVu WHERE MaDV = @MaDV;

    IF @@ROWCOUNT = 0
        THROW 50042, N'Dịch vụ không tồn tại.', 1;

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS MaSD;
END
GO

CREATE OR ALTER PROCEDURE sp_SuDungDichVu_LayTheoPhieu
    @MaDP INT, @MaPhong INT = NULL       -- NULL = mọi phòng của phiếu
AS
BEGIN
    SELECT sd.MaSD, sd.MaDP, p.SoPhong, dv.TenDV, dv.DonViTinh,
           sd.SoLuong, sd.DonGia, sd.SoLuong * sd.DonGia AS ThanhTien, sd.NgaySuDung
    FROM SuDungDichVu sd
    JOIN DichVu dv ON dv.MaDV = sd.MaDV
    JOIN Phong p   ON p.MaPhong = sd.MaPhong
    WHERE sd.MaDP = @MaDP
      AND (@MaPhong IS NULL OR sd.MaPhong = @MaPhong)
    ORDER BY sd.NgaySuDung;
END
GO

CREATE OR ALTER PROCEDURE sp_SuDungDichVu_Xoa
    @MaSD INT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM SuDungDichVu sd
               JOIN HoaDon hd ON hd.MaDP = sd.MaDP
               WHERE sd.MaSD = @MaSD)
        THROW 50043, N'Không thể xóa: phiếu này đã lập hóa đơn.', 1;

    DELETE FROM SuDungDichVu WHERE MaSD = @MaSD;
END
GO

/* ---------------------------------------------------------------------
   10. Trả phòng: xem trước tiền (chưa lưu gì)
       Số đêm = số ngày từ ngày nhận đến hôm nay, tối thiểu 1 đêm
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_TraPhong_ChiTietPhong
    @MaDP INT
AS
BEGIN
    SELECT p.SoPhong, lp.TenLoai, ct.NgayNhanThucTe,
           ISNULL(ct.NgayTraThucTe, GETDATE()) AS NgayTra,
           x.SoDem, ct.DonGia, x.SoDem * ct.DonGia AS ThanhTien
    FROM ChiTietDatPhong ct
    JOIN Phong p      ON p.MaPhong = ct.MaPhong
    JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai
    CROSS APPLY (SELECT CASE
                   WHEN DATEDIFF(DAY, ct.NgayNhanThucTe, ISNULL(ct.NgayTraThucTe, GETDATE())) < 1 THEN 1
                   ELSE DATEDIFF(DAY, ct.NgayNhanThucTe, ISNULL(ct.NgayTraThucTe, GETDATE()))
                 END AS SoDem) x
    WHERE ct.MaDP = @MaDP AND ct.NgayNhanThucTe IS NOT NULL
    ORDER BY p.SoPhong;
END
GO

CREATE OR ALTER PROCEDURE sp_TraPhong_TinhTien
    @MaDP INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM DatPhong WHERE MaDP = @MaDP AND TrangThai = N'Đã nhận')
        THROW 50050, N'Phiếu không ở trạng thái "Đã nhận".', 1;

    DECLARE @TienPhong DECIMAL(18,0), @TienDichVu DECIMAL(18,0), @TienCoc DECIMAL(18,0);

    SELECT @TienPhong = SUM(ct.DonGia *
             CASE WHEN DATEDIFF(DAY, ct.NgayNhanThucTe, GETDATE()) < 1 THEN 1
                  ELSE DATEDIFF(DAY, ct.NgayNhanThucTe, GETDATE()) END)
    FROM ChiTietDatPhong ct
    WHERE ct.MaDP = @MaDP AND ct.NgayNhanThucTe IS NOT NULL;

    SELECT @TienDichVu = ISNULL(SUM(SoLuong * DonGia), 0)
    FROM SuDungDichVu WHERE MaDP = @MaDP;

    SELECT @TienCoc = TienCoc FROM DatPhong WHERE MaDP = @MaDP;

    SELECT @MaDP AS MaDP,
           ISNULL(@TienPhong, 0) AS TienPhong,
           @TienDichVu AS TienDichVu,
           ISNULL(@TienPhong, 0) + @TienDichVu AS TongTruocGiam,
           @TienCoc AS TienCoc;
END
GO

/* ---------------------------------------------------------------------
   11. Trả phòng + lập hóa đơn (1 giao dịch)
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_HoaDon_Lap
    @MaDP INT, @MaNV INT,
    @GiamGia DECIMAL(18,0) = 0,
    @PhuongThucTT NVARCHAR(30) = N'Tiền mặt'
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM DatPhong WHERE MaDP = @MaDP AND TrangThai = N'Đã nhận')
        THROW 50050, N'Phiếu không ở trạng thái "Đã nhận".', 1;
    IF EXISTS (SELECT 1 FROM HoaDon WHERE MaDP = @MaDP)
        THROW 50051, N'Phiếu này đã có hóa đơn.', 1;
    IF @GiamGia < 0
        THROW 50052, N'Giảm giá không được âm.', 1;

    BEGIN TRY
        BEGIN TRAN;

        DECLARE @Now DATETIME = GETDATE();

        UPDATE ChiTietDatPhong SET NgayTraThucTe = @Now
        WHERE MaDP = @MaDP AND NgayTraThucTe IS NULL;

        DECLARE @TienPhong DECIMAL(18,0), @TienDichVu DECIMAL(18,0), @TienCoc DECIMAL(18,0);

        SELECT @TienPhong = SUM(DonGia *
                 CASE WHEN DATEDIFF(DAY, NgayNhanThucTe, NgayTraThucTe) < 1 THEN 1
                      ELSE DATEDIFF(DAY, NgayNhanThucTe, NgayTraThucTe) END)
        FROM ChiTietDatPhong WHERE MaDP = @MaDP;

        SELECT @TienDichVu = ISNULL(SUM(SoLuong * DonGia), 0)
        FROM SuDungDichVu WHERE MaDP = @MaDP;

        SELECT @TienCoc = TienCoc FROM DatPhong WHERE MaDP = @MaDP;

        IF @GiamGia > @TienPhong + @TienDichVu
            THROW 50052, N'Giảm giá lớn hơn tổng tiền.', 1;

        INSERT INTO HoaDon (NgayLap, TienPhong, TienDichVu, GiamGia, TongTien, PhuongThucTT, MaDP, MaNV)
        VALUES (@Now, @TienPhong, @TienDichVu, @GiamGia,
                @TienPhong + @TienDichVu - @GiamGia, @PhuongThucTT, @MaDP, @MaNV);

        DECLARE @MaHD INT = SCOPE_IDENTITY();

        UPDATE DatPhong SET TrangThai = N'Đã trả' WHERE MaDP = @MaDP;
        UPDATE Phong SET TrangThai = N'Đang dọn'
        WHERE MaPhong IN (SELECT MaPhong FROM ChiTietDatPhong WHERE MaDP = @MaDP);

        COMMIT;

        SELECT @MaHD AS MaHD,
               @TienPhong + @TienDichVu - @GiamGia AS TongTien,
               @TienCoc AS TienCoc,
               @TienPhong + @TienDichVu - @GiamGia - @TienCoc AS ConPhaiTra;  -- âm = trả lại khách
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK;
        THROW;
    END CATCH
END
GO

/* ---------------------------------------------------------------------
   12. Hóa đơn: danh sách, tìm kiếm, xem / in
   --------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE sp_HoaDon_LayDanhSach
    @TuNgay DATE = NULL, @DenNgay DATE = NULL,
    @TuKhoa NVARCHAR(100) = NULL         -- mã HĐ, tên / CCCD / SĐT khách
AS
BEGIN
    SELECT hd.MaHD, hd.NgayLap, hd.MaDP, kh.HoTen AS TenKhach, kh.SDT,
           hd.TienPhong, hd.TienDichVu, hd.GiamGia, hd.TongTien, hd.PhuongThucTT,
           nv.HoTen AS NhanVienLap
    FROM HoaDon hd
    JOIN DatPhong dp  ON dp.MaDP = hd.MaDP
    JOIN KhachHang kh ON kh.MaKH = dp.MaKH
    JOIN NhanVien nv  ON nv.MaNV = hd.MaNV
    WHERE (@TuNgay  IS NULL OR hd.NgayLap >= @TuNgay)
      AND (@DenNgay IS NULL OR hd.NgayLap < DATEADD(DAY, 1, @DenNgay))
      AND (@TuKhoa  IS NULL
           OR CAST(hd.MaHD AS VARCHAR(10)) = @TuKhoa
           OR kh.HoTen LIKE N'%' + @TuKhoa + N'%'
           OR kh.CCCD  LIKE '%' + @TuKhoa + '%'
           OR kh.SDT   LIKE '%' + @TuKhoa + '%')
    ORDER BY hd.NgayLap DESC;
END
GO

-- Phần đầu hóa đơn (để in)
CREATE OR ALTER PROCEDURE sp_HoaDon_LayThongTin
    @MaHD INT
AS
BEGIN
    SELECT hd.MaHD, hd.NgayLap, hd.MaDP,
           kh.HoTen AS TenKhach, kh.CCCD, kh.SDT, kh.DiaChi,
           nv.HoTen AS NhanVienLap,
           hd.TienPhong, hd.TienDichVu, hd.GiamGia, hd.TongTien,
           dp.TienCoc, hd.TongTien - dp.TienCoc AS ConPhaiTra, hd.PhuongThucTT
    FROM HoaDon hd
    JOIN DatPhong dp  ON dp.MaDP = hd.MaDP
    JOIN KhachHang kh ON kh.MaKH = dp.MaKH
    JOIN NhanVien nv  ON nv.MaNV = hd.MaNV
    WHERE hd.MaHD = @MaHD;
END
GO

-- Các dòng trong hóa đơn: tiền phòng + dịch vụ (để in)
CREATE OR ALTER PROCEDURE sp_HoaDon_LayDongChiTiet
    @MaHD INT
AS
BEGIN
    DECLARE @MaDP INT = (SELECT MaDP FROM HoaDon WHERE MaHD = @MaHD);

    SELECT N'Phòng ' + p.SoPhong + N' (' + lp.TenLoai + N')' AS NoiDung,
           CASE WHEN DATEDIFF(DAY, ct.NgayNhanThucTe, ct.NgayTraThucTe) < 1 THEN 1
                ELSE DATEDIFF(DAY, ct.NgayNhanThucTe, ct.NgayTraThucTe) END AS SoLuong,
           N'đêm' AS DonViTinh, ct.DonGia,
           ct.DonGia * CASE WHEN DATEDIFF(DAY, ct.NgayNhanThucTe, ct.NgayTraThucTe) < 1 THEN 1
                            ELSE DATEDIFF(DAY, ct.NgayNhanThucTe, ct.NgayTraThucTe) END AS ThanhTien
    FROM ChiTietDatPhong ct
    JOIN Phong p      ON p.MaPhong = ct.MaPhong
    JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai
    WHERE ct.MaDP = @MaDP

    UNION ALL

    SELECT dv.TenDV + N' - P.' + p.SoPhong, sd.SoLuong, dv.DonViTinh, sd.DonGia,
           sd.SoLuong * sd.DonGia
    FROM SuDungDichVu sd
    JOIN DichVu dv ON dv.MaDV = sd.MaDV
    JOIN Phong p   ON p.MaPhong = sd.MaPhong
    WHERE sd.MaDP = @MaDP;
END
GO
