USE QuanLyGaRan;
GO

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, TenHienThi, LoaiTaiKhoan) 
VALUES 
('nhanvien1', '123456', N'Thu ngân ca sáng', 0),
('nhanvien2', '123456', N'Thu ngân ca tối', 0);
GO

-- Kiểm tra lại toàn bộ danh sách tài khoản hiện có
SELECT * FROM TaiKhoan;

USE QuanLyGaRan;
GO

IF COL_LENGTH('HoaDon', 'NgayThanhToan') IS NULL
    ALTER TABLE HoaDon ADD NgayThanhToan DATETIME DEFAULT GETDATE();

IF COL_LENGTH('HoaDon', 'TongTien') IS NULL
    ALTER TABLE HoaDon ADD TongTien FLOAT DEFAULT 0;
GO

-- Thêm sẵn 3 hóa đơn mẫu để mở tab Doanh Thu là thấy số liệu ngay
INSERT INTO HoaDon (MaBan, NgayThanhToan, TongTien, TrangThai)
VALUES 
(1, DATEADD(DAY, -1, GETDATE()), 145000, 1),
(2, GETDATE(), 210000, 1),
(3, GETDATE(), 85000, 1);
GO