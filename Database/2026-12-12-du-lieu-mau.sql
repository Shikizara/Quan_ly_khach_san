USE QLKhachSan;
GO
INSERT INTO LoaiPhong (TenLoai, SoNguoiToiDa, GiaTheoDem, MoTa) VALUES
(N'Đơn', 1, 400000, N'1 giường đơn'),
(N'Đôi', 2, 600000, N'1 giường đôi'),
(N'Gia đình', 4, 1000000, N'2 giường đôi'),
(N'VIP', 2, 1500000, N'Hướng biển, bồn tắm');
GO
INSERT INTO Phong (SoPhong, Tang, MaLoai) VALUES
('101', 1, 1), ('102', 1, 1), ('103', 1, 2);
-- bạn thêm tiếp đến khoảng 15–20 phòng, tầng 1–4
GO
INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, VaiTro, MaNV) VALUES
('admin', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2), N'Admin', 1);