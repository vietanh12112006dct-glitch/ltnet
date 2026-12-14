using DAL;
using DTO;
using System.Collections.Generic;

namespace BLL
{
    public class BanAnBLL
    {
        private static BanAnBLL instance;
        public static BanAnBLL Instance
        {
            get { if (instance == null) instance = new BanAnBLL(); return instance; }
            private set { instance = value; }
        }
        private BanAnBLL() { }

        public List<BanAnDTO> LayDanhSachBan()
        {
            return BanAnDAL.Instance.LayDanhSachBan();
        }
    }
}