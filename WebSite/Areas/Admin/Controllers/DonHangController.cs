using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;
using WebSite.Models;

namespace WebSite.Areas.Admin.Controllers
{
    // Controller quản lý đơn hàng phía Admin: xem, cập nhật trạng thái, xóa
    public class DonHangController : Controller
    {
        // Danh sách tất cả đơn hàng, dùng SP loadHoaDon có JOIN lấy thông tin tài khoản
        public ActionResult Index()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            ViewData["lst"] = DonHang.toList(Connect_SQL.Query("loadHoaDon"));
            return View();
        }

        // Chi tiết đơn hàng - tải master theo MaDH rồi load danh sách SP trong đơn
        public ActionResult Detail(string id)
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);
            if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

            SqlParameter[] paramMaster = { new SqlParameter("@ma", SqlDbType.Int) { Value = id } };
            DataTable dtDH = Connect_SQL.Query("getDonHangById", paramMaster);
            if (dtDH.Rows.Count == 0) return RedirectToAction("Index");

            DonHang dh = DonHang.getDonHang(dtDH.Rows[0]);

            SqlParameter[] paramDetail = { new SqlParameter("@madh", SqlDbType.Int) { Value = id } };
            string sqlDetail = @"SELECT c.MaDH, c.MaSP, s.TenSP, c.SoLuong, c.GiaMua
                                 FROM dbo.ChiTietDonHang c
                                 JOIN dbo.SanPham s ON c.MaSP = s.MaSP
                                 WHERE c.MaDH = @madh";
            DataTable dtDetail = Connect_SQL.Query(sqlDetail, paramDetail);
            foreach (DataRow dr in dtDetail.Rows)
                dh.DanhSachSanPham.Add(ChiTietDonHang.getChiTiet(dr));

            ViewData["dh"] = dh;
            return View();
        }

        // Cập nhật trạng thái đơn hàng (0=chờ duyệt, 1=đã giao)
        [HttpPost]
        public ActionResult UpdateStatus(string id, int status)
        {
            if (string.IsNullOrEmpty(id)) return new EmptyResult();

            DonHang dh = new DonHang();
            dh.MaDH = id;
            dh.UpdateStatus(status);

            return Redirect("~/Admin/DonHang/Index");
        }

        // Xóa đơn hàng theo MaDH - gọi SP deleteDonHang
        [HttpPost]
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return new EmptyResult();

            DonHang.Delete(id);

            return Redirect("~/Admin/DonHang/Index");
        }
    }
}