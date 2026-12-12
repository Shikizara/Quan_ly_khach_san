USE QLKhachSan;
GO
-- Chạy file này trên CSDL MỚI TẠO (vừa chạy lại tao-csdl.sql) để mã tự tăng bắt đầu từ 1

-- 1. Loại phòng (MaLoai 1..4)
INSERT INTO LoaiPhong (TenLoai, SoNguoiToiDa, GiaTheoDem, MoTa) VALUES
(N'Đơn',      1,  400000, N'1 giường đơn'),
(N'Đôi',      2,  600000, N'1 giường đôi'),
(N'Gia đình', 4, 1000000, N'2 giường đôi'),
(N'VIP',      2, 1500000, N'Hướng biển, bồn tắm');
GO

-- 2. Phòng: 4 tầng x 5 phòng
INSERT INTO Phong (SoPhong, Tang, MaLoai) VALUES
('101',1,1), ('102',1,1), ('103',1,1), ('104',1,2), ('105',1,2),
('201',2,2), ('202',2,2), ('203',2,2), ('204',2,1), ('205',2,1),
('301',3,3), ('302',3,3), ('303',3,3), ('304',3,2), ('305',3,2),
('401',4,4), ('402',4,4), ('403',4,4), ('404',4,3), ('405',4,3);
UPDATE Phong SET TrangThai = N'Bảo trì', GhiChu = N'Hỏng điều hòa' WHERE SoPhong = '405';
GO

-- 3. Nhân viên (MaNV 1..5)
INSERT INTO NhanVien (HoTen, GioiTinh, NgaySinh, CCCD, SDT, ChucVu) VALUES
(N'Nguyễn Văn An',   N'Nam', '1988-05-12', '001088000001', '0901000001', N'Quản lý'),
(N'Trần Thị Bình',   N'Nữ',  '1998-08-20', '001098000002', '0901000002', N'Lễ tân'),
(N'Lê Văn Cường',    N'Nam', '1997-03-15', '001097000003', '0901000003', N'Lễ tân'),
(N'Phạm Thị Dung',   N'Nữ',  '2000-11-02', '001200000004', '0901000004', N'Lễ tân'),
(N'Hoàng Minh Đức',  N'Nam', '1999-07-25', '001099000005', '0901000005', N'Lễ tân');
GO

-- 4. Tài khoản: mật khẩu mặc định 123456
INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, VaiTro, MaNV) VALUES
('admin',  CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2), N'Admin',  1),
('letan1', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2), N'Lễ tân', 2),
('letan2', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2), N'Lễ tân', 3),
('letan3', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2), N'Lễ tân', 4),
('letan4', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2), N'Lễ tân', 5);
UPDATE TaiKhoan SET TrangThai = 0 WHERE TenDangNhap = 'letan4';  -- 1 tài khoản bị khóa để demo
GO

-- 5. Khách hàng
INSERT INTO KhachHang (HoTen, GioiTinh, CCCD, SDT, Email, DiaChi, QuocTich) VALUES
(N'Vũ Thị Hoa',      N'Nữ',  '030195000011', '0912000011', 'hoa.vu@gmail.com',   N'Hải Dương', N'Việt Nam'),
(N'Đỗ Văn Hùng',     N'Nam', '030190000012', '0912000012', NULL,                 N'Hà Nội',    N'Việt Nam'),
(N'Bùi Thị Lan',     N'Nữ',  '030196000013', '0912000013', 'lan.bui@gmail.com',  N'Bắc Ninh',  N'Việt Nam'),
(N'Ngô Quang Minh',  N'Nam', '030185000014', '0912000014', NULL,                 N'Hải Phòng', N'Việt Nam'),
(N'Đặng Thu Ngân',   N'Nữ',  '030199000015', '0912000015', 'ngan.dang@gmail.com',N'Hà Nội',    N'Việt Nam'),
(N'Trịnh Văn Phúc',  N'Nam', '030188000016', '0912000016', NULL,                 N'Nam Định',  N'Việt Nam'),
(N'Lý Thị Quỳnh',    N'Nữ',  '030197000017', '0912000017', NULL,                 N'Thái Bình', N'Việt Nam'),
(N'Mai Văn Sơn',     N'Nam', '030192000018', '0912000018', 'son.mai@gmail.com',  N'Hưng Yên',  N'Việt Nam'),
(N'Phan Thị Trang',  N'Nữ',  '030201000019', '0912000019', NULL,                 N'Hà Nam',    N'Việt Nam'),
(N'Cao Minh Tuấn',   N'Nam', '030194000020', '0912000020', NULL,                 N'Hà Nội',    N'Việt Nam'),
(N'John Smith',      N'Nam', 'C12345678',    '0987000021', 'john.s@gmail.com',   N'London',    N'Anh'),
(N'Kim Ji Won',      N'Nữ',  'M98765432',    '0987000022', NULL,                 N'Seoul',     N'Hàn Quốc');
GO

-- 6. Dịch vụ
INSERT INTO DichVu (TenDV, DonViTinh, DonGia) VALUES
(N'Nước suối',     N'chai',  15000),
(N'Nước ngọt',     N'lon',   20000),
(N'Bia',           N'lon',   30000),
(N'Ăn sáng',       N'suất',  80000),
(N'Giặt ủi',       N'kg',    40000),
(N'Thuê xe máy',   N'ngày', 150000),
(N'Đưa đón sân bay', N'lượt', 300000),
(N'Massage',       N'lần',  350000);
GO

-- Kiểm tra
SELECT * FROM LoaiPhong; SELECT * FROM Phong; SELECT * FROM NhanVien;
SELECT * FROM TaiKhoan;  SELECT * FROM KhachHang; SELECT * FROM DichVu;