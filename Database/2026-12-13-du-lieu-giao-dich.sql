USE QLKhachSan;
GO
/* =====================================================================
   DỮ LIỆU GIAO DỊCH MẪU: khoảng 6 tháng đặt phòng, dịch vụ, hóa đơn
   để form thống kê có số liệu khi demo.
   Chạy SAU 2026-12-12-du-lieu-mau.sql, trên CSDL chưa có giao dịch nào.
   Ngày được tính lùi từ ngày chạy script, nên chạy lúc nào cũng có dữ liệu "6 tháng gần nhất".
   ===================================================================== */
SET NOCOUNT ON;

IF EXISTS (SELECT 1 FROM DatPhong)
BEGIN
    RAISERROR(N'Bảng DatPhong đã có dữ liệu. Hãy chạy lại tao-csdl.sql và du-lieu-mau.sql trước.', 16, 1);
    RETURN;
END

DECLARE @HomNay DATE = CAST(GETDATE() AS DATE);
DECLARE @i INT = 1;

-- 58 lượt lưu trú đã trả phòng, cách nhau 3 ngày
WHILE @i <= 58
BEGIN
    DECLARE @NgayNhan DATE   = DATEADD(DAY, @i * 3 - 178, @HomNay);
    DECLARE @SoDem    INT    = 1 + @i % 4;
    DECLARE @NgayTra  DATE   = DATEADD(DAY, @SoDem, @NgayNhan);
    DECLARE @GioNhan  DATETIME = DATEADD(HOUR, 14, CAST(@NgayNhan AS DATETIME));
    DECLARE @GioTra   DATETIME = DATEADD(HOUR, 12, CAST(@NgayTra AS DATETIME));
    DECLARE @MaKH     INT    = @i % 12 + 1;
    DECLARE @MaNV     INT    = @i % 3 + 2;              -- lễ tân 2, 3, 4
    DECLARE @Phong1   INT    = (@i * 7) % 19 + 1;       -- phòng 1..19 (bỏ phòng 20 đang bảo trì)
    DECLARE @Phong2   INT    = CASE WHEN @i % 5 = 0 THEN (@i * 7 + 3) % 19 + 1 END;
    DECLARE @TienCoc  DECIMAL(18,0) = CASE WHEN @i % 2 = 0 THEN 200000 ELSE 0 END;
    DECLARE @MaDP INT;

    INSERT INTO DatPhong (NgayDat, NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai, MaKH, MaNV)
    VALUES (DATEADD(DAY, -2, CAST(@NgayNhan AS DATETIME)), @NgayNhan, @NgayTra,
            @TienCoc, N'Đã trả', @MaKH, @MaNV);
    SET @MaDP = SCOPE_IDENTITY();

    INSERT INTO ChiTietDatPhong (MaDP, MaPhong, NgayNhanThucTe, NgayTraThucTe, DonGia)
    SELECT @MaDP, p.MaPhong, @GioNhan, @GioTra, lp.GiaTheoDem
    FROM Phong p JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai
    WHERE p.MaPhong IN (@Phong1, @Phong2);

    -- 1 đến 2 dịch vụ cho phòng đầu tiên
    INSERT INTO SuDungDichVu (MaDP, MaPhong, MaDV, SoLuong, DonGia, NgaySuDung)
    SELECT @MaDP, @Phong1, dv.MaDV, 1 + @i % 3, dv.DonGia, DATEADD(HOUR, 20, CAST(@NgayNhan AS DATETIME))
    FROM DichVu dv
    WHERE dv.MaDV = @i % 8 + 1
       OR (@i % 3 = 0 AND dv.MaDV = (@i + 3) % 8 + 1);

    -- Hóa đơn
    DECLARE @TienPhong  DECIMAL(18,0) = (SELECT SUM(DonGia * @SoDem) FROM ChiTietDatPhong WHERE MaDP = @MaDP);
    DECLARE @TienDichVu DECIMAL(18,0) = (SELECT ISNULL(SUM(SoLuong * DonGia), 0) FROM SuDungDichVu WHERE MaDP = @MaDP);
    DECLARE @GiamGia    DECIMAL(18,0) = CASE WHEN @i % 10 = 0 THEN 100000 ELSE 0 END;

    INSERT INTO HoaDon (NgayLap, TienPhong, TienDichVu, GiamGia, TongTien, PhuongThucTT, MaDP, MaNV)
    VALUES (@GioTra, @TienPhong, @TienDichVu, @GiamGia, @TienPhong + @TienDichVu - @GiamGia,
            CASE @i % 3 WHEN 0 THEN N'Tiền mặt' WHEN 1 THEN N'Chuyển khoản' ELSE N'Thẻ' END,
            @MaDP, @MaNV);

    SET @i += 1;
END

-- 1 phiếu đã hủy
INSERT INTO DatPhong (NgayDat, NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai, MaKH, MaNV)
VALUES (DATEADD(DAY, -10, @HomNay), DATEADD(DAY, -5, @HomNay), DATEADD(DAY, -3, @HomNay), 0, N'Đã hủy', 3, 2);
INSERT INTO ChiTietDatPhong (MaDP, MaPhong, DonGia)
VALUES (SCOPE_IDENTITY(), 11, 1000000);

-- 1 khách đang ở phòng 101 (nhận hôm qua, trả sau 2 ngày) + đã dùng dịch vụ
DECLARE @MaDPDangO INT;
INSERT INTO DatPhong (NgayDat, NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai, MaKH, MaNV)
VALUES (DATEADD(DAY, -3, @HomNay), DATEADD(DAY, -1, @HomNay), DATEADD(DAY, 2, @HomNay), 300000, N'Đã nhận', 1, 2);
SET @MaDPDangO = SCOPE_IDENTITY();
INSERT INTO ChiTietDatPhong (MaDP, MaPhong, NgayNhanThucTe, DonGia)
VALUES (@MaDPDangO, 1, DATEADD(HOUR, 14, CAST(DATEADD(DAY, -1, @HomNay) AS DATETIME)), 400000);
INSERT INTO SuDungDichVu (MaDP, MaPhong, MaDV, SoLuong, DonGia, NgaySuDung)
VALUES (@MaDPDangO, 1, 4, 2, 80000, DATEADD(HOUR, 7, CAST(@HomNay AS DATETIME)));
UPDATE Phong SET TrangThai = N'Đang ở' WHERE MaPhong = 1;

-- 1 phiếu đặt trước cho phòng 401 + 402 (nhận sau 3 ngày)
DECLARE @MaDPDat INT;
INSERT INTO DatPhong (NgayDat, NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai, MaKH, MaNV)
VALUES (GETDATE(), DATEADD(DAY, 3, @HomNay), DATEADD(DAY, 5, @HomNay), 1000000, N'Đã đặt', 11, 3);
SET @MaDPDat = SCOPE_IDENTITY();
INSERT INTO ChiTietDatPhong (MaDP, MaPhong, DonGia)
VALUES (@MaDPDat, 16, 1500000), (@MaDPDat, 17, 1500000);
GO

-- Kiểm tra nhanh
SELECT COUNT(*) AS SoPhieuDat FROM DatPhong;
SELECT COUNT(*) AS SoHoaDon, SUM(TongTien) AS TongDoanhThu FROM HoaDon;
