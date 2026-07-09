using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using WebSite.Models;

namespace WebSite.Controllers
{
    // Controller quản lý giỏ hàng và đơn hàng, giỏ hàng lưu trong Session["cart"]
    public class GioHangController : Controller
    {
        // Thêm sản phẩm vào giỏ - nếu đã có thì tăng SoLuong, chưa có thì query DB và thêm mới
        public ActionResult Add(string id)
        {
            if (Regex.IsMatch(id ?? "", @"^\d+$"))
            {
                List<GioHang> lst = Session["cart"] as List<GioHang> ?? new List<GioHang>();

                GioHang existingItem = null;
                for (int i = 0; i < lst.Count; i++)
                {
                    if (lst[i].Ma == id)
                    {
                        existingItem = lst[i];
                        break;
                    }
                }
                if (existingItem != null)
                {
                    existingItem.SoLuong++;
                }
                else
                {
                    SqlParameter[] parameters = { new SqlParameter("@ma", SqlDbType.Int) { Value = id } };
                    DataTable dt = Connect_SQL.Query("SELECT * FROM dbo.SanPham WHERE MaSP = @ma", parameters);

                    if (dt.Rows.Count > 0)
                    {
                        SanPham sp = SanPham.getSP(dt.Rows[0]);
                        GioHang gh = new GioHang(sp.MaSP, sp.TenSX + " " + sp.TenSP, 1, sp.GiaSP);
                        lst.Add(gh);
                    }
                }
                Session["cart"] = lst;
            }
            return Redirect(Request.UrlReferrer?.ToString() ?? "/");
        }

        // Xóa sản phẩm khỏi giỏ theo MaSP, redirect về trang trước
        public ActionResult Remove(string id)
        {
            List<GioHang> lst = Session["cart"] as List<GioHang>;
            if (lst != null && Regex.IsMatch(id ?? "", @"^\d+$"))
            {
                int index = -1;
                for (int i = 0; i < lst.Count; i++)
                {
                    if (lst[i].Ma == id)
                    {
                        index = i;
                        break;
                    }
                }
                if (index != -1)
                {
                    lst.RemoveAt(index);
                    Session["cart"] = lst;
                }
            }
            return Redirect(Request.UrlReferrer?.ToString() ?? "/");
        }

        // Lịch sử đơn hàng - tải đơn hàng của user đang đăng nhập, kèm chi tiết sản phẩm từng đơn
        public ActionResult donHang()
        {
            if (Session["id"] == null) return RedirectToAction("Login", "Home");
            SqlParameter[] paramMaster = {
                new SqlParameter("@ma", SqlDbType.Int) { Value = Session["id"]}
            };
            List<DonHang> dsDonHang = DonHang.toList(Connect_SQL.Query("getHoaDon", paramMaster));
            foreach (var dh in dsDonHang)
            {
                SqlParameter[] paramDetail = { new SqlParameter("@madh", SqlDbType.Int) { Value = dh.MaDH }};

                string sqlDetail = @"SELECT c.MaDH, c.MaSP, s.TenSP, c.SoLuong, c.GiaMua
                             FROM dbo.ChiTietDonHang c
                             JOIN dbo.SanPham s ON c.MaSP = s.MaSP
                             WHERE c.MaDH = @madh";

                DataTable dtDetail = Connect_SQL.Query(sqlDetail, paramDetail);
                foreach (DataRow dr in dtDetail.Rows)
                {
                    dh.DanhSachSanPham.Add(ChiTietDonHang.getChiTiet(dr));
                }
            }
            ViewData["lst"] = dsDonHang;
            return View();
        }

        // Xử lý thanh toán: cập nhật số lượng từ form, tính tổng tiền, tạo đơn hàng master/detail, xóa giỏ
        [HttpPost]
        public ActionResult ThanhToan()
        {
            if (Session["id"] == null) return RedirectToAction("Login", "Home");

            List<GioHang> cart = Session["cart"] as List<GioHang>;
            if (cart == null || cart.Count == 0) return RedirectToAction("Index", "Home");

            string[] maSPs = Request.Form.GetValues("masp");
            string[] soLuongs = Request.Form.GetValues("soluong");
            if (maSPs != null && soLuongs != null && maSPs.Length == soLuongs.Length)
            {
                for (int i = 0; i < maSPs.Length; i++)
                {
                    int sl;
                    if (!int.TryParse(soLuongs[i], out sl) || sl <= 0) continue;

                    for (int j = 0; j < cart.Count; j++)
                    {
                        if (cart[j].Ma == maSPs[i])
                        {
                            cart[j].SoLuong = sl;
                            break;
                        }
                    }
                }
            }

            try
            {
                double tongTien = 0;
                foreach (var item in cart) tongTien += (item.Gia * item.SoLuong);

                SqlParameter[] paramMaster = {
                    new SqlParameter("@matk", SqlDbType.Int) { Value = Session["id"] },
                    new SqlParameter("@tongtien", SqlDbType.Float) { Value = tongTien }
                };
                DataTable dtOrder = Connect_SQL.Query("taoDonHang_Master", paramMaster);
                string newOrderId = dtOrder.Rows[0][0].ToString();

                // Chèn từng sản phẩm vào ChiTietDonHang với GiaMua là snapshot giá lúc mua
                foreach (var item in cart)
                {
                    SqlParameter[] paramDetail = {
                        new SqlParameter("@madh", SqlDbType.Int) { Value = newOrderId },
                        new SqlParameter("@masp", SqlDbType.Int) { Value = item.Ma },
                        new SqlParameter("@soluong", SqlDbType.Int) { Value = item.SoLuong },
                        new SqlParameter("@giamua", SqlDbType.Float) { Value = item.Gia }
                    };
                    Connect_SQL.NonQuery("taoDonHang_Detail", paramDetail);
                }

                Session["cart"] = null;
            }
            catch
            {
            }

            return RedirectToAction("donHang", "GioHang");
        }
    }
}
