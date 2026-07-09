using System;

namespace WebSite.Models
{
    // Đại diện cho một mục trong giỏ hàng, lưu tạm trong Session["cart"], không có bảng DB
    public class GioHang
    {
        public string Ma { get; set; }
        public string Ten { get; set; }
        public int SoLuong { get; set; }
        public double Gia { get; set; }

        // Tính toán thành tiền, không có setter
        public double ThanhTien
        {
            get { return this.SoLuong * this.Gia; }
        }

        public GioHang()
        {
            this.Ma = "";
            this.Ten = "";
            this.SoLuong = 0;
            this.Gia = 0;
        }

        public GioHang(string ma, string ten, int sl, double gia)
        {
            this.Ma = ma;
            this.Ten = ten;
            this.SoLuong = sl;
            this.Gia = gia;
        }
    }
}
