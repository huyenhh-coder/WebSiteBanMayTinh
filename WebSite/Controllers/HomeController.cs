using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebSite.Models;

namespace WebSite.Controllers
{
    // Controller chính phía người dùng: trang chủ, tìm kiếm, lọc SP, đăng nhập, đăng ký, thông tin cá nhân
    public class HomeController : Controller
    {
        static List<NhaSX> nhasx = new List<NhaSX>();
        static List<LoaiSP> loaisp = new List<LoaiSP>();
        static List<SanPham> sanpham = new List<SanPham>();

        // Trang chủ - tải danh sách nhà SX, loại SP và sản phẩm, phân trang theo QueryString ?id=
        [HttpGet]
        public ActionResult Index()
        {
            nhasx = NhaSX.toList(Connect_SQL.Query("loadSanXuat"));
            loaisp = LoaiSP.toList(Connect_SQL.Query("loadLoaiSP"));
            sanpham = loadSanPham();
            ViewData["nhasx"] = nhasx;
            ViewData["loaisp"] = loaisp;
            ViewData["list"] = sanpham;
            try
            {
                ViewBag.id = Convert.ToInt16(Request["id"]);
            }
            catch
            {
                ViewBag.id = 0;
            }
            return View();
        }

        // Tìm kiếm (submit="tim") hoặc lọc/sắp xếp sản phẩm theo các điều kiện từ form
        [HttpPost]
        public ActionResult Index(string submit)
        {
            try
            {
                ViewBag.id = Convert.ToInt16(Request["id"]);
            }
            catch
            {
                ViewBag.id = 0;
            }
            if (submit == "tim")
            {
                string keyword = Request.Form["search"];
                SqlParameter[] parameters =
                {
                    new SqlParameter("@key", SqlDbType.NVarChar) { Value = keyword }
                };
                sanpham = SanPham.toList(Connect_SQL.Query("searchSanPham", parameters));
                ViewBag.filterSearch = keyword;
            }
            else
            {
                // Xây dựng câu SQL động theo nhà SX, loại SP, khoảng giá và thứ tự sắp xếp
                string radio = Request.Form["radio"];
                string nhasxVal = Request.Form["nhasx"];
                string loaispVal = Request.Form["loaisp"];
                string minVal = Request.Form["min"];
                string maxVal = Request.Form["max"];

                string sql = "SELECT MaSP, TenSP, SoLuong, GiaSP, BaoHanh, ManHinh, CPU, Ram, BoNho, VGA, Pin, SanPham.MaLoai, tb1.TenLoai, SanPham.MaSX, tb2.TenSX " +
                             "FROM dbo.SanPham " +
                             "JOIN dbo.LoaiSP AS tb1 ON SanPham.MaLoai = tb1.MaLoai " +
                             "JOIN dbo.NhaSX AS tb2 ON SanPham.MaSX = tb2.MaSX";

                var conditions = new List<string>();

                if (!string.IsNullOrEmpty(nhasxVal))
                    conditions.Add("SanPham.MaSX = " + Convert.ToInt32(nhasxVal));

                if (!string.IsNullOrEmpty(loaispVal))
                    conditions.Add("SanPham.MaLoai = " + Convert.ToInt32(loaispVal));

                if (!string.IsNullOrEmpty(minVal))
                    conditions.Add("GiaSP >= " + Convert.ToInt32(minVal));

                if (!string.IsNullOrEmpty(maxVal))
                    conditions.Add("GiaSP <= " + Convert.ToInt32(maxVal));

                if (conditions.Count > 0)
                    sql += " WHERE " + string.Join(" AND ", conditions);

                if (radio == "ASC" || radio == "DESC")
                    sql += " ORDER BY GiaSP " + radio;

                sanpham = SanPham.toList(Connect_SQL.Query(sql));

                ViewBag.filterRadio = radio;
                ViewBag.filterNhasx = nhasxVal;
                ViewBag.filterLoaisp = loaispVal;
                ViewBag.filterMin = minVal;
                ViewBag.filterMax = maxVal;
            }
            ViewData["nhasx"] = nhasx;
            ViewData["loaisp"] = loaisp;
            ViewData["list"] = sanpham;
            return View();
        }

        // Tải toàn bộ sản phẩm từ DB, có JOIN lấy TenLoai và TenSX
        public List<SanPham> loadSanPham()
        {
            List<SanPham> lst = new List<SanPham>();
            lst = SanPham.toList(Connect_SQL.Query("loadSanPham"));
            return lst;
        }

        // Trang đăng nhập - redirect về Index nếu đã đăng nhập
        [HttpGet]
        public ActionResult Login()
        {
            if (Session["user"] != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // Xử lý đăng nhập - gọi SP dangNhap, lưu id/user/admin/name vào Session
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            if (Session["user"] != null)
                return new HttpStatusCodeResult(404);
            if (username.Trim() != "" && password != "")
            {
                try
                {
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@user", SqlDbType.VarChar) { Value = username },
                        new SqlParameter("@pass", SqlDbType.VarChar) { Value = password },
                    };
                    TaiKhoan tk = TaiKhoan.getTaiKhoan(Connect_SQL.Query("dangNhap", parameters).Rows[0]);
                    if (tk.TenTK != "")
                    {
                        Session["id"] = tk.MaTK;
                        Session["user"] = tk.TenTK;
                        Session["admin"] = tk.Quyen;
                        Session["name"] = tk.HoTen;
                        return RedirectToAction("Index", "Home");
                    }
                }
                catch
                {
                }
            }
            return View();
        }

        // Trang đăng ký - redirect về Index nếu đã đăng nhập
        [HttpGet]
        public ActionResult Register()
        {
            if (Session["user"] != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // Xử lý đăng ký - validate đủ trường và password khớp, gọi SP dangKy với Quyen=0
        [HttpPost]
        public ActionResult Register(string name, string username, string email, string password, string repassword)
        {
            if (name.Trim() != "" && username.Trim() != "" && email.Trim() != "" && password.Trim() != "" && repassword.Trim() != "" && password == repassword)
            {
                try
                {
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@user", SqlDbType.VarChar) { Value = username },
                        new SqlParameter("@pass", SqlDbType.VarChar) { Value = password },
                        new SqlParameter("@hoten", SqlDbType.NVarChar) { Value = name },
                        new SqlParameter("@email", SqlDbType.VarChar) { Value = email },
                        new SqlParameter("@quyen", SqlDbType.Int) { Value = 0 }
                    };
                    Connect_SQL.NonQuery("dangKy", parameters);
                    return RedirectToAction("Login", "Home");
                }
                catch
                {
                    return View();
                }
            }
            return View();
        }

        // Đăng xuất - xóa Session và redirect về trang Login
        public ActionResult Logout()
        {
            if (Session["user"] == null)
                return new HttpStatusCodeResult(404);
            Session["id"] = null;
            Session["user"] = null;
            Session["admin"] = null;
            Session["naem"] = null;
            return RedirectToAction("Login", "Home");
        }

        // Trang thông tin cá nhân - đọc thông tin tài khoản hiện tại theo Session["id"]
        [HttpGet]
        public ActionResult Info()
        {
            if (Session["user"] == null)
                return RedirectToAction("Login", "Home");
            ViewData["info"] = TaiKhoan.getTaiKhoan(Connect_SQL.Query("SELECT * FROM dbo.TaiKhoan WHERE MaTK = " + Session["id"]).Rows[0]);
            return View();
        }

        // Cập nhật thông tin cá nhân - gọi SP updateTaiKhoan
        [HttpPost]
        public ActionResult updateInfo(string name, string username, string email, string phone, string address, string password, string repassword)
        {
            if (name.Trim() != "" && email.Trim() != "" && phone.Trim() !="" && address.Trim() != "")
            {
                try
                {
                    SqlParameter[] parameters =
                    {
                        new SqlParameter("@ma", SqlDbType.Int) { Value = Session["id"] },
                        new SqlParameter("@hoten", SqlDbType.NVarChar) { Value = name },
                        new SqlParameter("@diachi", SqlDbType.NVarChar) { Value = address },
                        new SqlParameter("@sdt", SqlDbType.Int) { Value = phone },
                        new SqlParameter("@email", SqlDbType.VarChar) { Value = email },
                        new SqlParameter("@quyen", SqlDbType.Int) { Value = 0 }
                    };
                    Connect_SQL.NonQuery("updateTaiKhoan", parameters);
                }
                catch
                {
                    return RedirectToAction("Info", "Home");
                }
            }
            return RedirectToAction("Info", "Home");
        }

        // Trang chi tiết sản phẩm - tải 1 SP theo MaSP bằng SP getSanPham
        [HttpGet]
        public ActionResult Detail(string id)
        {
            if (string.IsNullOrEmpty(id))
                return RedirectToAction("Index", "Home");
            SqlParameter[] parameters =
            {
                new SqlParameter("@ma", SqlDbType.Int) { Value = id },
            };
            ViewData["detail"] = SanPham.getSanPham(Connect_SQL.Query("getSanPham", parameters).Rows[0]);
            return View();
        }
    }
}
