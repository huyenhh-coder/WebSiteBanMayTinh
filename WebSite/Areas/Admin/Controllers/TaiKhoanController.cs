using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebSite.Models;

namespace WebSite.Areas.Admin.Controllers
{
    // Controller quản lý tài khoản phía Admin: xem, thêm, sửa, xóa
    public class TaiKhoanController : Controller
    {
        // Danh sách tất cả tài khoản
        public ActionResult Index()
        {
            ViewData["lst"] = TaiKhoan.toList(Connect_SQL.Query("SELECT * FROM dbo.TaiKhoan"));
            return View();
        }

        // Thông tin chi tiết 1 tài khoản theo MaTK
        public ActionResult Info(string id)
        {
            if (String.IsNullOrEmpty(id))
            {
                return new EmptyResult();
            }
            ViewData["info"] = TaiKhoan.getTaiKhoan(Connect_SQL.Query("SELECT * FROM dbo.TaiKhoan WHERE MaTK = " + id).Rows[0]);
            return View();
        }

        // Tạo tài khoản mới - Admin có thể đặt Quyen (0=khách, 1=admin)
        [HttpPost]
        public ActionResult Create(FormCollection form)
        {
            int sdt = string.IsNullOrEmpty(form["SDT"]) ? 0 : Convert.ToInt32(form["SDT"]);

            TaiKhoan tkMoi = new TaiKhoan(
                form["TenTK"],
                form["MatKhau"],
                form["HoTen"],
                form["DiaChi"],
                sdt,
                form["Email"],
                Convert.ToInt32(form["Quyen"])
            );

            tkMoi.Insert();
            return Redirect("~/Admin/Taikhoan/Index");
        }

        // Cập nhật thông tin tài khoản - không thay đổi mật khẩu
        [HttpPost]
        public ActionResult Edit(string id, FormCollection form)
        {
            if (String.IsNullOrEmpty(id))
            {
                return new EmptyResult();
            }

            TaiKhoan tkSua = new TaiKhoan();
            tkSua.MaTK = id;
            tkSua.HoTen = form["HoTen"];
            tkSua.DiaChi = form["DiaChi"];
            tkSua.SDT = string.IsNullOrEmpty(form["SDT"]) ? 0 : Convert.ToInt32(form["SDT"]);
            tkSua.Email = form["Email"];
            tkSua.Quyen = Convert.ToInt32(form["Quyen"]);

            tkSua.Update();

            return Redirect("~/Admin/Taikhoan/Index");
        }

        // Xóa tài khoản theo MaTK
        public ActionResult Delete(string id)
        {
            if (String.IsNullOrEmpty(id))
            {
                return new EmptyResult();
            }
            TaiKhoan.Delete(id);
            return Redirect("~/Admin/Taikhoan/Index");
        }
    }
}