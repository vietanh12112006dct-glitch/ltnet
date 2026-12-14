USE QuanLyGaRan;
GO

CREATE TABLE TaiKhoan (
    TenDangNhap NVARCHAR(50) PRIMARY KEY,
    MatKhau NVARCHAR(50) NOT NULL,
    TenHienThi NVARCHAR(100) NOT NULL,
    LoaiTaiKhoan INT DEFAULT 0
);

CREATE TABLE DanhMuc (
    MaDM INT IDENTITY(1,1) PRIMARY KEY,
    TenDM NVARCHAR(100) NOT NULL
);

CREATE TABLE MonAn (
    MaMon INT IDENTITY(1,1) PRIMARY KEY,
    TenMon NVARCHAR(100) NOT NULL,
    DonGia FLOAT NOT NULL DEFAULT 0,
    MaDM INT FOREIGN KEY REFERENCES DanhMuc(MaDM)
);

CREATE TABLE BanAn (
    MaBan INT IDENTITY(1,1) PRIMARY KEY,
    TenBan NVARCHAR(50) NOT NULL,
    TrangThai NVARCHAR(50) DEFAULT N'Trống'
);

CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap DATETIME DEFAULT GETDATE(),
    MaBan INT FOREIGN KEY REFERENCES BanAn(MaBan),
    TongTien FLOAT DEFAULT 0,
    TrangThai INT DEFAULT 0
);

CREATE TABLE ChiTietHoaDon (
    MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaMon INT FOREIGN KEY REFERENCES MonAn(MaMon),
    SoLuong INT NOT NULL DEFAULT 1,
    ThanhTien FLOAT NOT NULL DEFAULT 0
);
GO

INSERT INTO TaiKhoan VALUES (N'admin', N'123', N'Chủ quán Gà Rán', 1);
INSERT INTO TaiKhoan VALUES (N'nv', N'123', N'Thu ngân ca sáng', 0);

INSERT INTO DanhMuc (TenDM) VALUES (N'Gà Rán'), (N'Burger & Cơm'), (N'Combo Tiết Kiệm'), (N'Nước Uống');

INSERT INTO MonAn (TenMon, DonGia, MaDM) VALUES 
(N'Đùi gà rán giòn cay', 35000, 1),
(N'Cánh gà sốt mật ong (4 miếng)', 55000, 1),
(N'Burger Gà Quay', 45000, 2),
(N'Cơm Gà Xối Mỡ', 40000, 2),
(N'Combo Gà Rán + Khoai + Pepsi', 79000, 3),
(N'Pepsi Tươi', 15000, 4);

INSERT INTO BanAn (TenBan) VALUES (N'Mang về'), (N'Bàn 01'), (N'Bàn 02'), (N'Bàn 03'), (N'Bàn 04');
GO