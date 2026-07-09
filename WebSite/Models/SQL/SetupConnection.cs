using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebSite.Models
{
    // Cấu hình chuỗi kết nối SQL Server Express, dùng chung toàn ứng dụng
    class SetupConnection
    {
        public static SqlConnection connection =
            new SqlConnection("Server=.\\SQLEXPRESS;Database=DBWebSite;User Id=sa;Password=Admin@123;");
    }
}
