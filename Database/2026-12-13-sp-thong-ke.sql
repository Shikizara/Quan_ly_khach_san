USE QLKhachSan;
GO
/* =====================================================================
   STORED PROCEDURE THỐNG KÊ, BÁO CÁO
   Chỉ tính hóa đơn đã lập (doanh thu thực tế)
   ===================================================================== */

-- 1. Tổng quan trong khoảng ngày (các ô số liệu đầu form thống kê)
CREATE OR ALTER PROCEDURE sp_ThongKe_TongQuan
    @TuNgay DATE, @DenNgay DATE
AS
BEGIN
    SELECT COUNT(*)                       AS SoHoaDon,
           ISNULL(SUM(hd.TongTien), 0)    AS DoanhThu,
           ISNULL(SUM(hd.TienPhong), 0)   AS DoanhThuPhong,
           ISNULL(SUM(hd.TienDichVu), 0)  AS DoanhThuDichVu,
           COUNT(DISTINCT dp.MaKH)        AS SoKhach
    FROM HoaDon hd
    JOIN DatPhong dp ON dp.MaDP = hd.MaDP
    WHERE hd.NgayLap >= @TuNgay AND hd.NgayLap < DATEADD(DAY, 1, @DenNgay);
END
GO

-- 2. Doanh thu 12 tháng của 1 năm (tháng không có doanh thu vẫn hiện số 0, để vẽ biểu đồ)
CREATE OR ALTER PROCEDURE sp_ThongKe_DoanhThuTheoThang
    @Nam INT
AS
BEGIN
    SELECT t.Thang,
           COUNT(hd.MaHD)                AS SoHoaDon,
           ISNULL(SUM(hd.TienPhong), 0)  AS DoanhThuPhong,
           ISNULL(SUM(hd.TienDichVu), 0) AS DoanhThuDichVu,
           ISNULL(SUM(hd.TongTien), 0)   AS DoanhThu
    FROM (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12)) t(Thang)
    LEFT JOIN HoaDon hd
           ON MONTH(hd.NgayLap) = t.Thang AND YEAR(hd.NgayLap) = @Nam
    GROUP BY t.Thang
    ORDER BY t.Thang;
END
GO

-- 3. Doanh thu theo từng ngày trong khoảng
CREATE OR ALTER PROCEDURE sp_ThongKe_DoanhThuKhoangNgay
    @TuNgay DATE, @DenNgay DATE
AS
BEGIN
    SELECT CAST(hd.NgayLap AS DATE) AS Ngay,
           COUNT(*)                 AS SoHoaDon,
           SUM(hd.TongTien)         AS DoanhThu
    FROM HoaDon hd
    WHERE hd.NgayLap >= @TuNgay AND hd.NgayLap < DATEADD(DAY, 1, @DenNgay)
    GROUP BY CAST(hd.NgayLap AS DATE)
    ORDER BY Ngay;
END
GO

-- 4. Hóa đơn có giá trị cao nhất
CREATE OR ALTER PROCEDURE sp_HoaDon_GiaTriCaoNhat
    @Top INT = 5
AS
BEGIN
    SELECT TOP (@Top) WITH TIES
           hd.MaHD, hd.NgayLap, kh.HoTen AS TenKhach,
           hd.TienPhong, hd.TienDichVu, hd.GiamGia, hd.TongTien
    FROM HoaDon hd
    JOIN DatPhong dp  ON dp.MaDP = hd.MaDP
    JOIN KhachHang kh ON kh.MaKH = dp.MaKH
    ORDER BY hd.TongTien DESC;
END
GO

-- 5. Dịch vụ được dùng nhiều nhất trong khoảng ngày
CREATE OR ALTER PROCEDURE sp_DichVu_DungNhieuNhat
    @TuNgay DATE, @DenNgay DATE, @Top INT = 5
AS
BEGIN
    SELECT TOP (@Top)
           dv.MaDV, dv.TenDV, dv.DonViTinh,
           SUM(sd.SoLuong)              AS TongSoLuong,
           COUNT(DISTINCT sd.MaDP)      AS SoLuotKhach,
           SUM(sd.SoLuong * sd.DonGia)  AS DoanhThu
    FROM SuDungDichVu sd
    JOIN DichVu dv ON dv.MaDV = sd.MaDV
    WHERE sd.NgaySuDung >= @TuNgay AND sd.NgaySuDung < DATEADD(DAY, 1, @DenNgay)
    GROUP BY dv.MaDV, dv.TenDV, dv.DonViTinh
    ORDER BY TongSoLuong DESC;
END
GO

-- 6. Khách hàng chi tiêu nhiều nhất
CREATE OR ALTER PROCEDURE sp_KhachHang_ChiTieuNhieuNhat
    @Top INT = 5
AS
BEGIN
    SELECT TOP (@Top)
           kh.MaKH, kh.HoTen, kh.SDT,
           COUNT(hd.MaHD)   AS SoLanLuuTru,
           SUM(hd.TongTien) AS TongChiTieu
    FROM HoaDon hd
    JOIN DatPhong dp  ON dp.MaDP = hd.MaDP
    JOIN KhachHang kh ON kh.MaKH = dp.MaKH
    GROUP BY kh.MaKH, kh.HoTen, kh.SDT
    ORDER BY TongChiTieu DESC;
END
GO

-- 7. Công suất phòng trong 1 tháng: số đêm có khách / số ngày của tháng
CREATE OR ALTER PROCEDURE sp_ThongKe_CongSuatPhong
    @Thang INT, @Nam INT
AS
BEGIN
    DECLARE @DauThang DATE = DATEFROMPARTS(@Nam, @Thang, 1);
    DECLARE @DauThangSau DATE = DATEADD(MONTH, 1, @DauThang);
    DECLARE @SoNgay INT = DATEDIFF(DAY, @DauThang, @DauThangSau);

    SELECT p.SoPhong, lp.TenLoai,
           ISNULL(SUM(x.SoDem), 0) AS SoDemCoKhach,
           @SoNgay AS SoNgayTrongThang,
           CAST(ISNULL(SUM(x.SoDem), 0) * 100.0 / @SoNgay AS DECIMAL(5,1)) AS TyLePhanTram
    FROM Phong p
    JOIN LoaiPhong lp ON lp.MaLoai = p.MaLoai
    LEFT JOIN ChiTietDatPhong ct ON ct.MaPhong = p.MaPhong AND ct.NgayNhanThucTe IS NOT NULL
    OUTER APPLY (
        -- phần thời gian lưu trú rơi vào tháng đang xét
        SELECT DATEDIFF(DAY,
                 CASE WHEN CAST(ct.NgayNhanThucTe AS DATE) > @DauThang
                      THEN CAST(ct.NgayNhanThucTe AS DATE) ELSE @DauThang END,
                 CASE WHEN CAST(ISNULL(ct.NgayTraThucTe, GETDATE()) AS DATE) < @DauThangSau
                      THEN CAST(ISNULL(ct.NgayTraThucTe, GETDATE()) AS DATE) ELSE @DauThangSau END
               ) AS SoDem
        WHERE ct.MaPhong IS NOT NULL
          AND CAST(ct.NgayNhanThucTe AS DATE) < @DauThangSau
          AND CAST(ISNULL(ct.NgayTraThucTe, GETDATE()) AS DATE) > @DauThang
    ) x
    GROUP BY p.SoPhong, lp.TenLoai
    ORDER BY TyLePhanTram DESC, p.SoPhong;
END
GO

-- 8. Loại phòng được đặt nhiều nhất trong khoảng ngày (không tính phiếu đã hủy)
CREATE OR ALTER PROCEDURE sp_LoaiPhong_DatNhieuNhat
    @TuNgay DATE, @DenNgay DATE
AS
BEGIN
    SELECT lp.MaLoai, lp.TenLoai,
           COUNT(x.MaPhong) AS SoLuotDat
    FROM LoaiPhong lp
    LEFT JOIN (
        SELECT p.MaLoai, ct.MaPhong, ct.DonGia
        FROM ChiTietDatPhong ct
        JOIN DatPhong dp ON dp.MaDP = ct.MaDP
        JOIN Phong p     ON p.MaPhong = ct.MaPhong
        WHERE dp.TrangThai <> N'Đã hủy'
          AND dp.NgayDat >= @TuNgay AND dp.NgayDat < DATEADD(DAY, 1, @DenNgay)
    ) x ON x.MaLoai = lp.MaLoai
    GROUP BY lp.MaLoai, lp.TenLoai
    ORDER BY SoLuotDat DESC;
END
GO
