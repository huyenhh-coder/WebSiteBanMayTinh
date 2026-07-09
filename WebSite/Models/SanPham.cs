using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace WebSite.Models
{
    // Model sản phẩm - ánh xạ bảng dbo.SanPham, gồm cả TenLoai/TenSX từ JOIN
    public class SanPham
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public double GiaSP { get; set; }
        public int BaoHanh { get; set; }
        public double MaHinh { get; set; }
        public string CPU { get; set; }
        public int Ram { get; set; }
        public int BoNho { get; set; }
        public string VGA { get; set; }
        public int Pin { get; set; }
        public string MaLoai { get; set; }
        public string TenLoai { get; set; }
        public string MaSX { get; set; }
        public string TenSX { get; set; }

        public SanPham()
        {
        }

        // Constructor thêm mới - không có MaSP, DB tự tăng
        public SanPham(string ten, int sl, double gia, int bh, double mh, string cpu, int ram, int bonho, string vga, int pin, string loai, string sx)
        {
            this.TenSP = ten;
            this.SoLuong = sl;
            this.GiaSP = gia;
            this.BaoHanh = bh;
            this.MaHinh = mh;
            this.CPU = cpu;
            this.Ram = ram;
            this.BoNho = bonho;
            this.VGA = vga;
            this.Pin = pin;
            this.MaLoai = loai;
            this.MaSX = sx;
        }

        // Constructor cập nhật - có MaSP để xác định bản ghi
        public SanPham(string ma, string ten, int sl, double gia, int bh, double mh, string cpu, int ram, int bonho, string vga, int pin, string loai, string sx)
        {
            this.MaSP = ma;
            this.TenSP = ten;
            this.SoLuong = sl;
            this.GiaSP = gia;
            this.BaoHanh = bh;
            this.MaHinh = mh;
            this.CPU = cpu;
            this.Ram = ram;
            this.BoNho = bonho;
            this.VGA = vga;
            this.Pin = pin;
            this.MaLoai = loai;
            this.MaSX = sx;
        }

        // Ánh xạ DataRow từ query JOIN NhaSX, LoaiSP sang SanPham đầy đủ (có TenLoai, TenSX)
        public static SanPham getSanPham(DataRow dr)
        {
            SanPham sp = new SanPham();
            sp.MaSP = dr[0].ToString();
            sp.TenSP = dr[1].ToString();
            sp.SoLuong = Convert.ToInt32(dr[2]);
            sp.GiaSP = Convert.ToDouble(dr[3]);
            sp.BaoHanh = Convert.ToInt32(dr[4]);
            sp.MaHinh = Convert.ToDouble(dr[5]);
            sp.CPU = dr[6].ToString();
            sp.Ram = Convert.ToInt32(dr[7]);
            sp.BoNho = Convert.ToInt32(dr[8]);
            sp.VGA = dr[9].ToString();
            sp.Pin = Convert.ToInt32(dr[10]);
            sp.MaLoai = dr[11].ToString();
            sp.TenLoai = dr[12].ToString();
            sp.MaSX = dr[13].ToString();
            sp.TenSX = dr[14].ToString();
            return sp;
        }

        // Ánh xạ DataRow từ SELECT trực tiếp bảng SanPham (không JOIN), dùng khi thêm vào giỏ hàng
        public static SanPham getSP(DataRow dr)
        {
            SanPham sp = new SanPham();
            sp.MaSP = dr[0].ToString();
            sp.TenSP = dr[1].ToString();
            sp.SoLuong = Convert.ToInt32(dr[2]);
            sp.GiaSP = Convert.ToDouble(dr[3]);
            sp.BaoHanh = Convert.ToInt32(dr[4]);
            sp.MaHinh = Convert.ToDouble(dr[5]);
            sp.CPU = dr[6].ToString();
            sp.Ram = Convert.ToInt32(dr[7]);
            sp.BoNho = Convert.ToInt32(dr[8]);
            sp.VGA = dr[9].ToString();
            sp.Pin = Convert.ToInt32(dr[10]);
            sp.MaLoai = dr[11].ToString();
            sp.MaSX = dr[12].ToString();
            return sp;
        }

        // Chuyển DataTable (không JOIN) sang List - dùng getSP
        public static List<SanPham> toList2(DataTable dt)
        {
            List<SanPham> lst = new List<SanPham>();
            foreach (DataRow dr in dt.Rows)
            {
                lst.Add(getSP(dr));
            }
            return lst;
        }

        // Chuyển DataTable (có JOIN) sang List - dùng getSanPham
        public static List<SanPham> toList(DataTable dt)
        {
            List<SanPham> lst = new List<SanPham>();
            foreach (DataRow dr in dt.Rows)
            {
                lst.Add(getSanPham(dr));
            }
            return lst;
        }

        // Thêm sản phẩm mới vào DB - gọi SP insertSanPham
        public void Insert()
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ten", SqlDbType.NVarChar) { Value = this.TenSP },
                new SqlParameter("@sl", SqlDbType.Int) { Value = this.SoLuong },
                new SqlParameter("@gia", SqlDbType.Int) { Value = this.GiaSP },
                new SqlParameter("@bh", SqlDbType.Int) { Value = this.BaoHanh },
                new SqlParameter("@mh", SqlDbType.Float) { Value = this.MaHinh },
                new SqlParameter("@cpu", SqlDbType.NVarChar) { Value = this.CPU },
                new SqlParameter("@ram", SqlDbType.Int) { Value = this.Ram },
                new SqlParameter("@bonho", SqlDbType.Int) { Value = this.BoNho },
                new SqlParameter("@vga", SqlDbType.NVarChar) { Value = this.VGA },
                new SqlParameter("@pin", SqlDbType.Int) { Value = this.Pin },
                new SqlParameter("@loai", SqlDbType.Int) { Value = Convert.ToInt32(this.MaLoai) },
                new SqlParameter("@sx", SqlDbType.Int) { Value = Convert.ToInt32(this.MaSX) }
            };
            Connect_SQL.NonQuery("insertSanPham", parameters);
        }

        // Cập nhật sản phẩm đã có trong DB - gọi SP updateSanPham
        public void Update()
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ma", SqlDbType.Int) { Value = Convert.ToInt32(this.MaSP) },
                new SqlParameter("@ten", SqlDbType.NVarChar) { Value = this.TenSP },
                new SqlParameter("@sl", SqlDbType.Int) { Value = this.SoLuong },
                new SqlParameter("@gia", SqlDbType.Int) { Value = this.GiaSP },
                new SqlParameter("@bh", SqlDbType.Int) { Value = this.BaoHanh },
                new SqlParameter("@mh", SqlDbType.Float) { Value = this.MaHinh },
                new SqlParameter("@cpu", SqlDbType.NVarChar) { Value = this.CPU },
                new SqlParameter("@ram", SqlDbType.Int) { Value = this.Ram },
                new SqlParameter("@bonho", SqlDbType.Int) { Value = this.BoNho },
                new SqlParameter("@vga", SqlDbType.NVarChar) { Value = this.VGA },
                new SqlParameter("@pin", SqlDbType.Int) { Value = this.Pin },
                new SqlParameter("@loai", SqlDbType.Int) { Value = Convert.ToInt32(this.MaLoai) },
                new SqlParameter("@sx", SqlDbType.Int) { Value = Convert.ToInt32(this.MaSX) }
            };
            Connect_SQL.NonQuery("updateSanPham", parameters);
        }

        // Xóa sản phẩm theo MaSP - gọi SP deleteSanPham (file ảnh xóa riêng ở Controller)
        public static void Delete(string id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ma", SqlDbType.Int) { Value = Convert.ToInt32(id) }
            };
            Connect_SQL.NonQuery("deleteSanPham", parameters);
        }
    }
}
