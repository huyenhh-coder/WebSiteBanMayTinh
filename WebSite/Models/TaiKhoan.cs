using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace WebSite.Models
{
    // Model tài khoản người dùng - ánh xạ bảng dbo.TaiKhoan, Quyen: 0=khách, 1=admin
    public class TaiKhoan
    {
        public string MaTK { get; set; }
        public string TenTK { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string DiaChi { get; set; }
        public int SDT { get; set; }
        public string Email { get; set; }
        public int Quyen { get; set; }

        public TaiKhoan()
        {
            this.TenTK = "";
            this.MatKhau = "";
            this.HoTen = "";
            this.DiaChi = "";
            this.SDT = 0;
            this.Email = "";
            this.Quyen = 0;
        }

        public TaiKhoan(string user, string pass, string hoten, string diachi, int sdt, string email, int quyen)
        {
            this.TenTK = user;
            this.MatKhau = pass;
            this.HoTen = hoten;
            this.DiaChi = diachi;
            this.SDT = sdt;
            this.Email = email;
            this.Quyen = quyen;
        }

        // Ánh xạ DataRow sang TaiKhoan, xử lý SDT có thể NULL trong DB
        public static TaiKhoan getTaiKhoan(DataRow dr)
        {
            TaiKhoan tk = new TaiKhoan();
            tk.MaTK = dr[0].ToString();
            tk.TenTK = dr[1].ToString();
            tk.MatKhau = dr[2].ToString();
            tk.HoTen = dr[3].ToString();
            tk.DiaChi = dr[4].ToString();
            tk.SDT = dr[5].ToString() != "" ? Convert.ToInt32(dr[5]) : 0;
            tk.Email = dr[6].ToString();
            tk.Quyen = Convert.ToInt32(dr[7]);
            return tk;
        }

        // Chuyển DataTable sang List<TaiKhoan>
        public static List<TaiKhoan> toList(DataTable dt)
        {
            List<TaiKhoan> lst = new List<TaiKhoan>();
            foreach(DataRow dr in dt.Rows)
            {
                lst.Add(getTaiKhoan(dr));
            }
            return lst;
        }

        // Thêm tài khoản mới - gọi SP dangKy, DiaChi/SDT có thể NULL
        public void Insert()
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@user", SqlDbType.VarChar) { Value = this.TenTK },
                new SqlParameter("@pass", SqlDbType.VarChar) { Value = this.MatKhau },
                new SqlParameter("@hoten", SqlDbType.NVarChar) { Value = this.HoTen },
                new SqlParameter("@diachi", SqlDbType.NVarChar) { Value = string.IsNullOrEmpty(this.DiaChi) ? (object)DBNull.Value : this.DiaChi },
                new SqlParameter("@sdt", SqlDbType.Int) { Value = this.SDT == 0 ? (object)DBNull.Value : this.SDT },
                new SqlParameter("@email", SqlDbType.VarChar) { Value = this.Email },
                new SqlParameter("@quyen", SqlDbType.Int) { Value = this.Quyen }
            };
            Connect_SQL.NonQuery("dangKy", parameters);
        }

        // Cập nhật thông tin tài khoản - gọi SP updateTaiKhoan
        public void Update()
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ma", SqlDbType.Int) { Value = Convert.ToInt32(this.MaTK) },
                new SqlParameter("@hoten", SqlDbType.NVarChar) { Value = this.HoTen },
                new SqlParameter("@diachi", SqlDbType.NVarChar) { Value = string.IsNullOrEmpty(this.DiaChi) ? (object)DBNull.Value : this.DiaChi },
                new SqlParameter("@sdt", SqlDbType.Int) { Value = this.SDT == 0 ? (object)DBNull.Value : this.SDT },
                new SqlParameter("@email", SqlDbType.VarChar) { Value = this.Email },
                new SqlParameter("@quyen", SqlDbType.Int) { Value = this.Quyen }
            };
            Connect_SQL.NonQuery("updateTaiKhoan", parameters);
        }

        // Xóa tài khoản theo MaTK
        public static void Delete(string id)
        {
            Connect_SQL.NonQuery("DELETE FROM dbo.TaiKhoan WHERE MaTK = " + id);
        }
    }
}
