using DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace DAL
{
    public class BanAnDAL
    {
        private static BanAnDAL instance;
        public static BanAnDAL Instance
        {
            get { if (instance == null) instance = new BanAnDAL(); return instance; }
            private set { instance = value; }
        }
        private BanAnDAL() { }

        public List<BanAnDTO> LayDanhSachBan()
        {
            List<BanAnDTO> list = new List<BanAnDTO>();
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM BanAn");
            foreach (DataRow item in data.Rows)
            {
                list.Add(new BanAnDTO
                {
                    MaBan = Convert.ToInt32(item["MaBan"]),
                    TenBan = item["TenBan"].ToString(),
                    TrangThai = item["TrangThai"].ToString()
                });
            }
            return list;
        }
    }
}