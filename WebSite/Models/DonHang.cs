using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WebSite.Models
{
    // Model đơn hàng master - ánh xạ bảng dbo.DonHang, TinTrang: 0=chờ duyệt, 1=đã giao
    public class DonHang
    {
        public string MaDH { get; set; }
        public string MaTK { get; set; }
        public string HoTen { get; set; }
        public string NgayDat { get; set; }
        public double TongTien { get; set; }
        public int TinTrang { get; set; }
        public List<ChiTietDonHang> DanhSachSanPham { get; set; }

        public DonHang()
        {
            this.DanhSachSanPham = new List<ChiTietDonHang>();
        }

        // Ánh xạ DataRow sang DonHang; HoTen chỉ có khi query JOIN TaiKhoan (Admin)
        public static DonHang getDonHang(DataRow dr)
        {
            DonHang dh = new DonHang();
            dh.MaDH = dr["MaDH"].ToString();
            dh.MaTK = dr["MaTK"].ToString();
            dh.TongTien = Convert.ToDouble(dr["TongTien"]);
            dh.NgayDat = Convert.ToDateTime(dr["NgayDat"]).ToString("dd-MM-yyyy HH:mm");
            dh.TinTrang = Convert.ToInt32(dr["TinTrang"]);
            if (dr.Table.Columns.Contains("HoTen"))
                dh.HoTen = dr["HoTen"].ToString();
            return dh;
        }

        // Chuyển DataTable sang List<DonHang>, DanhSachSanPham load riêng sau
        public static List<DonHang> toList(DataTable dt)
        {
            List<DonHang> lst = new List<DonHang>();
            foreach (DataRow dr in dt.Rows)
            {
                lst.Add(getDonHang(dr));
            }
            return lst;
        }

        // Cập nhật trạng thái đơn hàng - gọi SP updateTinhTrangDonHang
        public void UpdateStatus(int status)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@ma", SqlDbType.Int) { Value = Convert.ToInt32(this.MaDH) },
                new SqlParameter("@tinhtrang", SqlDbType.Int) { Value = status }
            };
            Connect_SQL.NonQuery("updateTinhTrangDonHang", parameters);
        }

        // Xóa đơn hàng theo MaDH - gọi SP deleteDonHang
        public static void Delete(string id)
        {
            SqlParameter[] parameters = { new SqlParameter("@ma", SqlDbType.Int) { Value = Convert.ToInt32(id) } };
            Connect_SQL.NonQuery("deleteDonHang", parameters);
        }
    }
}
