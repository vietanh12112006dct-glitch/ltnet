using System;
using System.Data;

namespace DAL
{
    public class HoaDonDAL
    {
        private static HoaDonDAL instance;
        public static HoaDonDAL Instance
        {
            get { if (instance == null) instance = new HoaDonDAL(); return instance; }
            private set { instance = value; }
        }
        private HoaDonDAL() { }

        public bool LuuHoaDonThanhToan(int maBan, double tongTien)
        {
            string query = string.Format(
                "INSERT INTO HoaDon (MaBan, NgayThanhToan, TongTien, TrangThai) VALUES ({0}, GETDATE(), {1}, 1)",
                maBan, tongTien
            );
            return DataProvider.Instance.ExecuteNonQuery(query) > 0;
        }

        public DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string query = string.Format(
                "SELECT hd.MaHD AS [Mã HĐ], b.TenBan AS [Bàn], hd.NgayThanhToan AS [Thời Gian], hd.TongTien AS [Tổng Tiền (VNĐ)] " +
                "FROM HoaDon hd JOIN BanAn b ON hd.MaBan = b.MaBan " +
                "WHERE hd.TrangThai = 1 AND CAST(hd.NgayThanhToan AS DATE) >= '{0}' AND CAST(hd.NgayThanhToan AS DATE) <= '{1}' " +
                "ORDER BY hd.NgayThanhToan DESC",
                tuNgay.ToString("yyyy-MM-dd"), denNgay.ToString("yyyy-MM-dd")
            );
            return DataProvider.Instance.ExecuteQuery(query);
        }
    }
}