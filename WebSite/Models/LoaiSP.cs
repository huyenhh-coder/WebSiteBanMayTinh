using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WebSite.Models
{
    // Model loại sản phẩm - ánh xạ bảng dbo.LoaiSP
    public class LoaiSP
    {
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }

        public LoaiSP()
        {
            this.MaLoai = "";
            this.TenLoai = "";
        }

        // Constructor thêm mới - chưa có MaLoai, DB tự tăng
        public LoaiSP(string tenLoai)
        {
            this.TenLoai = tenLoai;
        }

        // Constructor cập nhật - có MaLoai để xác định bản ghi
        public LoaiSP(string maLoai, string tenLoai)
        {
            this.MaLoai = maLoai;
            this.TenLoai = tenLoai;
        }

        // Ánh xạ DataRow sang LoaiSP
        public static LoaiSP getLoaiSP(DataRow dr)
        {
            LoaiSP sx = new LoaiSP();
            sx.MaLoai = dr[0].ToString();
            sx.TenLoai = dr[1].ToString();
            return sx;
        }

        // Chuyển DataTable sang List<LoaiSP>
        public static List<LoaiSP> toList(DataTable dt)
        {
            List<LoaiSP> lst = new List<LoaiSP>();
            foreach (DataRow dr in dt.Rows)
            {
                lst.Add(getLoaiSP(dr));
            }
            return lst;
        }

        // Thêm loại SP mới - gọi SP insertLoaiSP
        public void Insert()
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ten", SqlDbType.NVarChar) { Value = this.TenLoai }
            };
            Connect_SQL.NonQuery("insertLoaiSP", parameters);
        }

        // Cập nhật tên loại SP - gọi SP updateLoaiSP
        public void Update()
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ma", SqlDbType.Int) { Value = Convert.ToInt32(this.MaLoai) },
                new SqlParameter("@ten", SqlDbType.NVarChar) { Value = this.TenLoai }
            };
            Connect_SQL.NonQuery("updateLoaiSP", parameters);
        }

        // Xóa loại SP theo MaLoai - gọi SP deleteLoaiSP
        public static void Delete(string id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ma", SqlDbType.Int) { Value = Convert.ToInt32(id) }
            };
            Connect_SQL.NonQuery("deleteLoaiSP", parameters);
        }
    }
}