USE master;
IF DB_ID('QLKhachSan') IS NOT NULL
BEGIN
    ALTER DATABASE QLKhachSan SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLKhachSan;
END
GO
CREATE DATABASE QLKhachSan;
Go 
USE QLKhachSan;
GO
CREATE TABLE LoaiPhong (
	MaLoai INT IDENTITY(1,1) PRIMARY KEY,
	TenLoai NVARCHAR(50) NOT NULL UNIQUE,
	SoNguoiToiDa INT NOT NULL CHECK (SoNguoiToiDa > 0),
	GiaTheoDem DECIMAL(18,0) NOT NULL CHECK (GiaTheoDem >= 0),
	MoTa NVARCHAR(255) NULL
);
GO 
CREATE TABLE Phong (
	MaPhong INT IDENTITY(1,1) PRIMARY KEY,
	SoPhong VARCHAR(10) NOT NULL UNIQUE,
	Tang INT NOT NULL,
	TrangThai NVARCHAR(20) NOT NULL DEFAULT N'Trống' 
	CHECK (TrangThai IN (N'Trống', N'Đã đặt', N'Đang ở', N'Đang dọn', N'Bảo trì')),
	GhiChu NVARCHAR(255) NULL,
	MaLoai INT NOT NULL FOREIGN KEY REFERENCES
	LoaiPhong(MaLoai)
);
CREATE TABLE NhanVien (
    MaNV     INT IDENTITY(1,1) PRIMARY KEY,
    HoTen    NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(5)   NOT NULL CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    NgaySinh DATE          NULL,
    CCCD     VARCHAR(12)   NOT NULL UNIQUE,
    SDT      VARCHAR(10)   NOT NULL,
    ChucVu   NVARCHAR(50)  NOT NULL
);
GO

CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50)  PRIMARY KEY,
    MatKhauHash VARCHAR(64)  NOT NULL,            -- SHA-256 dạng hex = 64 ký tự
    VaiTro      NVARCHAR(20) NOT NULL CHECK (VaiTro IN (N'Admin', N'Lễ tân')),
    TrangThai   BIT          NOT NULL DEFAULT 1,  -- 1 = hoạt động, 0 = bị khóa
    MaNV        INT          NOT NULL UNIQUE FOREIGN KEY REFERENCES NhanVien(MaNV)
);
GO

CREATE TABLE KhachHang (
    MaKH     INT IDENTITY(1,1) PRIMARY KEY,
    HoTen    NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(5)   NOT NULL CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    CCCD     VARCHAR(20)   NOT NULL UNIQUE,       -- CCCD hoặc số hộ chiếu
    SDT      VARCHAR(15)   NOT NULL,
    Email    VARCHAR(100)  NULL,
    DiaChi   NVARCHAR(255) NULL,
    QuocTich NVARCHAR(50)  NOT NULL DEFAULT N'Việt Nam'
);
GO

CREATE TABLE DichVu (
    MaDV      INT IDENTITY(1,1) PRIMARY KEY,
    TenDV     NVARCHAR(100) NOT NULL UNIQUE,
    DonViTinh NVARCHAR(20)  NOT NULL,             -- lần, chai, suất, kg...
    DonGia    DECIMAL(18,0) NOT NULL CHECK (DonGia >= 0)
);
GO

CREATE TABLE DatPhong (
    MaDP           INT IDENTITY(1,1) PRIMARY KEY,
    NgayDat        DATETIME      NOT NULL DEFAULT GETDATE(),
    NgayNhanDuKien DATE          NOT NULL,
    NgayTraDuKien  DATE          NOT NULL,
    TienCoc        DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (TienCoc >= 0),
    TrangThai      NVARCHAR(20)  NOT NULL DEFAULT N'Đã đặt'
                   CHECK (TrangThai IN (N'Đã đặt', N'Đã nhận', N'Đã trả', N'Đã hủy')),
    MaKH           INT NOT NULL FOREIGN KEY REFERENCES KhachHang(MaKH),
    MaNV           INT NOT NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
    CHECK (NgayTraDuKien > NgayNhanDuKien)
);
GO

CREATE TABLE ChiTietDatPhong (
    MaDP           INT           NOT NULL FOREIGN KEY REFERENCES DatPhong(MaDP),
    MaPhong        INT           NOT NULL FOREIGN KEY REFERENCES Phong(MaPhong),
    NgayNhanThucTe DATETIME      NULL,            -- NULL = chưa nhận phòng
    NgayTraThucTe  DATETIME      NULL,            -- NULL = chưa trả phòng
    DonGia         DECIMAL(18,0) NOT NULL CHECK (DonGia >= 0),  -- giá/đêm lúc đặt
    PRIMARY KEY (MaDP, MaPhong),
    CHECK (NgayTraThucTe IS NULL OR NgayTraThucTe > NgayNhanThucTe)
);
GO

CREATE TABLE SuDungDichVu (
    MaSD       INT IDENTITY(1,1) PRIMARY KEY,
    MaDP       INT           NOT NULL,
    MaPhong    INT           NOT NULL,
    MaDV       INT           NOT NULL FOREIGN KEY REFERENCES DichVu(MaDV),
    SoLuong    INT           NOT NULL CHECK (SoLuong > 0),
    DonGia     DECIMAL(18,0) NOT NULL CHECK (DonGia >= 0),      -- giá lúc dùng
    NgaySuDung DATETIME      NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (MaDP, MaPhong) REFERENCES ChiTietDatPhong(MaDP, MaPhong)
);
GO


CREATE TABLE HoaDon (
    MaHD         INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap      DATETIME      NOT NULL DEFAULT GETDATE(),
    TienPhong    DECIMAL(18,0) NOT NULL CHECK (TienPhong >= 0),
    TienDichVu   DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (TienDichVu >= 0),
    GiamGia      DECIMAL(18,0) NOT NULL DEFAULT 0 CHECK (GiamGia >= 0),
    TongTien     DECIMAL(18,0) NOT NULL CHECK (TongTien >= 0),
    PhuongThucTT NVARCHAR(30)  NOT NULL
                 CHECK (PhuongThucTT IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ')),
    MaDP         INT NOT NULL UNIQUE FOREIGN KEY REFERENCES DatPhong(MaDP),
    MaNV         INT NOT NULL FOREIGN KEY REFERENCES NhanVien(MaNV)
);
GO