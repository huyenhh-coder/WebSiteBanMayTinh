using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Mvc;
using WebSite.Models;

namespace WebSite.Areas.Admin.Controllers
{
    // Controller quản lý sản phẩm phía Admin: xem, thêm, sửa, xóa SP kèm ảnh
    public class SanPhamController : Controller
    {
        // Trang danh sách sản phẩm - kiểm tra quyền Admin trước khi tải dữ liệu
        public ActionResult Index()
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            ViewData["NhaSX"] = new DanhMucController().loadNhaSX();
            ViewData["LoaiSP"] = new DanhMucController().loadLoaiSP();
            ViewData["list"] = loadSanPham();
            return View();
        }

        // Lấy danh sách tất cả sản phẩm từ DB bằng SP loadSanPham
        public List<SanPham> loadSanPham()
        {
            return SanPham.toList(Connect_SQL.Query("loadSanPham"));
        }

        // Thêm sản phẩm mới: insert DB → lấy MaSP vừa tạo → lưu tối đa 4 ảnh vào ~/Image/
        [HttpPost]
        public ActionResult insertSanPham(List<HttpPostedFileBase> files)
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            try
            {
                SanPham sp = new SanPham(
                    Request.Form["tensp"],
                    Convert.ToInt32(Request.Form["soluong"]),
                    Convert.ToDouble(Request.Form["gia"]),
                    Convert.ToInt32(Request.Form["baohanh"]),
                    Convert.ToDouble(Request.Form["manhinh"]),
                    Request.Form["cpu"],
                    Convert.ToInt32(Request.Form["ram"]),
                    Convert.ToInt32(Request.Form["bonho"]),
                    Request.Form["vga"],
                    Convert.ToInt32(Request.Form["pin"]),
                    Request.Form["loaisp"],
                    Request.Form["sx"]
                );

                sp.Insert();

                // Lấy MaSP vừa insert để đặt tên file ảnh theo format {MaSP}_{0-3}.png
                string ma = Connect_SQL.Query("SELECT MAX(MaSP) FROM dbo.SanPham").Rows[0][0].ToString();
                if (files != null)
                {
                    for (int i = 0; i < files.Count; i++)
                    {
                        if (files[i] != null && files[i].ContentLength > 0)
                        {
                            string _path = Path.Combine(Server.MapPath("~/Image"), ma + "_" + i.ToString() + ".png");
                            files[i].SaveAs(_path);
                        }
                    }
                }
            }
            catch {}

            return Redirect(Request.UrlReferrer.ToString());
        }

        // Cập nhật sản phẩm: update DB → ghi đè ảnh mới nếu có file upload
        [HttpPost]
        public ActionResult updateSanPham(List<HttpPostedFileBase> files)
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            SanPham sp = new SanPham(
                Request.Form["ma"],
                Request.Form["tensp"],
                Convert.ToInt32(Request.Form["soluong"]),
                Convert.ToDouble(Request.Form["gia"]),
                Convert.ToInt32(Request.Form["baohanh"]),
                Convert.ToDouble(Request.Form["manhinh"]),
                Request.Form["cpu"],
                Convert.ToInt32(Request.Form["ram"]),
                Convert.ToInt32(Request.Form["bonho"]),
                Request.Form["vga"],
                Convert.ToInt32(Request.Form["pin"]),
                Request.Form["loaisp"],
                Request.Form["sx"]
            );

            sp.Update();

            string ma = Request.Form["ma"];
            if (files != null)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    if (files[i] != null && files[i].ContentLength > 0)
                    {
                        string _path = Path.Combine(Server.MapPath("~/Image"), ma + "_" + i + ".png");
                        files[i].SaveAs(_path);
                    }
                }
            }

            return Redirect(Request.UrlReferrer.ToString());
        }

        // Xóa sản phẩm: xóa bản ghi DB → xóa 4 file ảnh liên quan trong ~/Image/ nếu tồn tại
        [HttpGet]
        public ActionResult deleteSanPham(string id)
        {
            if (Session["user"] == null || Convert.ToInt32(Session["admin"]) != 1)
                return new HttpStatusCodeResult(404);

            if (!string.IsNullOrEmpty(id))
            {
                SanPham.Delete(id);
                for (int i = 0; i < 4; i++)
                {
                    string path = Path.Combine(Server.MapPath("~/Image"), id + "_" + i + ".png");
                    if (System.IO.File.Exists(path))
                        System.IO.File.Delete(path);
                }
            }
            return Redirect(Request.UrlReferrer.ToString());
        }
    }
}
