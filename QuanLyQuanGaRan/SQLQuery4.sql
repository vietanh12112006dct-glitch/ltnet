-- 1. Xóa sạch dữ liệu cũ theo đúng thứ tự khóa ngoại (Chi tiết hóa đơn -> Món ăn -> Danh mục)
DELETE FROM ChiTietHoaDon;
DELETE FROM MonAn;
DELETE FROM DanhMuc;

-- Reset mã tự tăng về 0
DBCC CHECKIDENT ('MonAn', RESEED, 0);
DBCC CHECKIDENT ('DanhMuc', RESEED, 0);

-- 2. Thêm danh mục chuẩn (MaDM sẽ tự tăng từ 1 đến 5)
INSERT INTO DanhMuc (TenDM) VALUES
(N'Gà Giòn Vui Vẻ & Gà Sốt Cay'),   -- MaDM = 1
(N'Mì Ý'),                    -- MaDM = 2
(N'Burger & Cơm'),                  -- MaDM = 3
(N'Combo Nhóm & Gia Đình'),         -- MaDM = 4
(N'Món Phụ, Kem & Nước Uống');      -- MaDM = 5

-- 3. Thêm 29 món ăn & combo kèm đúng MaDM
INSERT INTO MonAn (TenMon, DonGia, MaDM) VALUES
-- Nhóm 1: Gà Giòn Vui Vẻ & Gà Sốt Cay
(N'01 Miếng Gà Giòn Vui Vẻ', 33000, 1),
(N'02 Miếng Gà Giòn Vui Vẻ', 63000, 1),
(N'01 Miếng Gà Sốt Cay', 35000, 1),
(N'02 Miếng Gà Sốt Cay', 68000, 1),
(N'01 Gà Giòn Vui Vẻ + Khoai Tây Vừa + Pepsi', 55000, 1),
(N'02 Gà Giòn Vui Vẻ + Khoai Tây Vừa + Pepsi', 85000, 1),

-- Nhóm 2: Mì Ý
(N'Mì Ý Jolly (Vừa)', 35000, 2),
(N'Mì Ý Jolly (Lớn)', 45000, 2),
(N'Combo Mì Ý + 01 Gà Giòn Vui Vẻ + Pepsi', 69000, 2),
(N'Combo Mì Ý + 02 Gà Không Xương + Pepsi', 59000, 2),

-- Nhóm 3: Burger & Cơm
(N'Jolly Hotdog', 30000, 3),
(N'Burger Gà Giòn', 40000, 3),
(N'Combo Burger Gà Giòn + Khoai Tây + Pepsi', 60000, 3),
(N'Cơm Gà Giòn Vui Vẻ + Súp Bí Đỏ', 48000, 3),
(N'Cơm Gà Sốt Cay + Súp Bí Đỏ', 50000, 3),

-- Nhóm 4: Combo Gia Đình / Nhóm Bạn
(N'Combo Tiệc Vui Vẻ (4 Gà Giòn + 2 Mì Ý + 2 Khoai + 4 Pepsi)', 215000, 4),
(N'Combo Nhóm 3 Người (3 Gà Giòn + 1 Mì Ý + 1 Khoai + 3 Pepsi)', 155000, 4),

-- Nhóm 5: Món Ăn Kèm, Kem & Nước Giải Khát
(N'Khoai Tây Chiên (Vừa)', 20000, 5),
(N'Khoai Tây Chiên (Lớn)', 28000, 5),
(N'Khoai Tây Lắc Vị BBQ', 25000, 5),
(N'Súp Bí Đỏ', 15000, 5),
(N'Bánh Pie Nhân Khoai Môn', 18000, 5),
(N'Kem Sundae Sô-cô-la', 15000, 5),
(N'Kem Sundae Dâu Tây', 15000, 5),
(N'Pepsi (Vừa)', 14000, 5),
(N'Pepsi (Lớn)', 18000, 5),
(N'7Up (Vừa)', 14000, 5),
(N'Trà Đào Hạt Chia', 25000, 5),
(N'Nước Suối Aquafina', 12000, 5);