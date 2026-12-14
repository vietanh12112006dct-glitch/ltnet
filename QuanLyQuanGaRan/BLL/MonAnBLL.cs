using DAL;
using DTO;
using System.Collections.Generic;

namespace BLL
{
    public class MonAnBLL
    {
        private static MonAnBLL instance;
        public static MonAnBLL Instance
        {
            get { if (instance == null) instance = new MonAnBLL(); return instance; }
            private set { instance = value; }
        }
        private MonAnBLL() { }

        public List<MonAnDTO> LayDanhSachMonAn()
        {
            return MonAnDAL.Instance.LayDanhSachMonAn();
        }
    }
}