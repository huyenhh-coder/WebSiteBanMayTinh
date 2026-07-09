using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient; 

namespace WebSite.Models
{
    // Model nhà sản xuất - ánh xạ bảng dbo.NhaSX
    public class NhaSX
    {
        public string MaSX { get; set; }
        public string TenSX { get; set; }

        public NhaSX()
        {
            this.MaSX = "";
            this.TenSX = "";
        }

        // Constructor thêm mới - chưa có MaSX, DB tự tăng
        public NhaSX(string tenSX)
        {
            this.TenSX = tenSX;
        }

        // Constructor cập nhật - có MaSX để xác định bản ghi
        public NhaSX(string maSX, string tenSX)
        {
            this.MaSX = maSX;
            this.TenSX = tenSX;
        }

        // Ánh xạ DataRow sang NhaSX
        public static NhaSX getNhaSX(DataRow dr)
        {
            NhaSX sx = new NhaSX();
            sx.MaSX = dr[0].ToString();
            sx.TenSX = dr[1].ToString();
            return sx;
        }

        // Chuyển DataTable sang List<NhaSX>
        public static List<NhaSX> toList(DataTable dt)
        {
            List<NhaSX> lst = new List<NhaSX>();
            foreach (DataRow dr in dt.Rows)
            {
                lst.Add(getNhaSX(dr));
            }
            return lst;
        }

        // Thêm nhà SX mới - gọi SP insertSanXuat
        public void Insert()
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ten", SqlDbType.NVarChar) { Value = this.TenSX }
            };
            Connect_SQL.NonQuery("insertSanXuat", parameters);
        }

        // Cập nhật tên nhà SX - gọi SP updateSanXuat
        public void Update()
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ma", SqlDbType.Int) { Value = Convert.ToInt32(this.MaSX) },
                new SqlParameter("@ten", SqlDbType.NVarChar) { Value = this.TenSX }
            };
            Connect_SQL.NonQuery("updateSanXuat", parameters);
        }

        // Xóa nhà SX theo MaSX - gọi SP deleteSanXuat
        public static void Delete(string id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ma", SqlDbType.Int) { Value = Convert.ToInt32(id) }
            };
            Connect_SQL.NonQuery("deleteSanXuat", parameters);
        }
    }
}