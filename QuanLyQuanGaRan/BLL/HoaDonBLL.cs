using System;
using System.Data;
using DAL;

namespace BLL
{
    public class HoaDonBLL
    {
        private static HoaDonBLL instance;
        public static HoaDonBLL Instance
        {
            get { if (instance == null) instance = new HoaDonBLL(); return instance; }
            private set { instance = value; }
        }
        private HoaDonBLL() { }

        public bool LuuHoaDonThanhToan(int maBan, double tongTien) => HoaDonDAL.Instance.LuuHoaDonThanhToan(maBan, tongTien);
        public DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay) => HoaDonDAL.Instance.LayDoanhThuTheoNgay(tuNgay, denNgay);
    }
}