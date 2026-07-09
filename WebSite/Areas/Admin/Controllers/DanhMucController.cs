using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebSite.Models;

namespace WebSite.Areas.Admin.Controllers
{
    // Controller quản lý danh mục: loại sản phẩm và nhà sản xuất
    public class DanhMucController : Controller
    {
        // Trang danh mục - kiểm tra quyền Admin
        public ActionResult Index()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);
            return View();
        }

        // Trang quản lý loại SP - tải danh sách loại SP
        public ActionResult LoaiSanPham()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            ViewData["list"] = loadLoaiSP();
            return View();
        }

        // Lấy danh sách tất cả loại SP từ DB bằng SP loadLoaiSP
        public List<LoaiSP> loadLoaiSP()
        {
            return LoaiSP.toList(Connect_SQL.Query("loadLoaiSP"));
        }

        // Thêm loại SP mới - đọc tên từ form, gọi SP insertLoaiSP
        [HttpPost]
        public ActionResult insertLoaiSP()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            if (Request.Form["ten"] != null)
            {
                LoaiSP loai = new LoaiSP(Request.Form["ten"]);
                loai.Insert();
            }
            return Redirect(Request.UrlReferrer.ToString());
        }

        // Cập nhật tên loại SP theo mã - gọi SP updateLoaiSP
        [HttpPost]
        public ActionResult updateLoaiSP()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            if (Request.Form["ten"] != null && Request.Form["ma"] != null)
            {

                LoaiSP loai = new LoaiSP(Request.Form["ma"], Request.Form["ten"]);
                loai.Update();
            }
            return Redirect(Request.UrlReferrer.ToString());
        }

        // Xóa loại SP theo mã - gọi SP deleteLoaiSP
        [HttpPost]
        public ActionResult deleteLoaiSP()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            if (Request.Form["ma"] != null)
            {

                LoaiSP.Delete(Request.Form["ma"]);
            }
            return Redirect(Request.UrlReferrer.ToString());
        }

        // Trang quản lý nhà SX - tải danh sách nhà sản xuất
        public ActionResult NhaSanXuat()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            ViewData["list"] = loadNhaSX();
            return View();
        }

        // Lấy danh sách tất cả nhà SX từ DB bằng SP loadSanXuat
        public List<NhaSX> loadNhaSX()
        {
            return NhaSX.toList(Connect_SQL.Query("loadSanXuat"));
        }

        // Thêm nhà SX mới - gọi SP insertSanXuat
        [HttpPost]
        public ActionResult insertNhaSX()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            if (Request.Form["ten"] != null)
            {
                NhaSX nsx = new NhaSX(Request.Form["ten"]);
                nsx.Insert();
            }
            return Redirect(Request.UrlReferrer.ToString());
        }

        // Cập nhật tên nhà SX theo mã - gọi SP updateSanXuat
        [HttpPost]
        public ActionResult updateNhaSX()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            if (Request.Form["ten"] != null && Request.Form["ma"] != null)
            {
                NhaSX nsx = new NhaSX(Request.Form["ma"], Request.Form["ten"]);
                nsx.Update();
            }
            return Redirect(Request.UrlReferrer.ToString());
        }

        // Xóa nhà SX theo mã - gọi SP deleteSanXuat
        [HttpPost]
        public ActionResult deleteNhaSX()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            if (Request.Form["ma"] != null)
            {
                NhaSX.Delete(Request.Form["ma"]);
            }
            return Redirect(Request.UrlReferrer.ToString());
        }
    }
}