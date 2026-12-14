using DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace DAL
{
    public class MonAnDAL
    {
        private static MonAnDAL instance;
        public static MonAnDAL Instance
        {
            get { if (instance == null) instance = new MonAnDAL(); return instance; }
            private set { instance = value; }
        }
        private MonAnDAL() { }

        public List<MonAnDTO> LayDanhSachMonAn()
        {
            List<MonAnDTO> list = new List<MonAnDTO>();
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM MonAn");
            foreach (DataRow item in data.Rows)
            {
                list.Add(new MonAnDTO
                {
                    MaMon = Convert.ToInt32(item["MaMon"]),
                    TenMon = item["TenMon"].ToString(),
                    DonGia = Convert.ToDouble(item["DonGia"]),
                    MaDM = Convert.ToInt32(item["MaDM"])
                });
            }
            return list;
        }
    }
}