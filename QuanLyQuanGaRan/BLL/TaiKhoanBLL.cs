using DAL;

namespace BLL
{
    public class TaiKhoanBLL
    {
        private static TaiKhoanBLL instance;
        public static TaiKhoanBLL Instance
        {
            get { if (instance == null) instance = new TaiKhoanBLL(); return instance; }
            private set { instance = value; }
        }
        private TaiKhoanBLL() { }

        public bool DangNhap(string user, string pass)
        {
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
                return false;
            return TaiKhoanDAL.Instance.KiemTraDangNhap(user, pass);
        }
    }
}