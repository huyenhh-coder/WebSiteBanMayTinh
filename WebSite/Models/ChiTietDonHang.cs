using System;
using System.Data;

namespace WebSite.Models
{
    // Chi tiết sản phẩm trong đơn hàng - GiaMua là snapshot giá tại thời điểm mua
    public class ChiTietDonHang
    {
        public string MaDH { get; set; }
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public double GiaMua { get; set; }

        public ChiTietDonHang() { }

        // Ánh xạ DataRow từ query JOIN ChiTietDonHang + SanPham
        public static ChiTietDonHang getChiTiet(DataRow dr)
        {
            ChiTietDonHang ct = new ChiTietDonHang();
            ct.MaDH = dr["MaDH"].ToString();
            ct.MaSP = dr["MaSP"].ToString();
            ct.TenSP = dr["TenSP"].ToString();
            ct.SoLuong = Convert.ToInt32(dr["SoLuong"]);
            ct.GiaMua = Convert.ToDouble(dr["GiaMua"]);
            return ct;
        }
    }
}
