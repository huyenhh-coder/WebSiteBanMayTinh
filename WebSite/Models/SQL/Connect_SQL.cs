using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace WebSite.Models
{
    // Lớp tiện ích kết nối DB - tự nhận dạng SQL Text hay Stored Procedure dựa vào dấu cách trong chuỗi lệnh
    public class Connect_SQL
    {
        // Thực thi truy vấn có kết quả trả về (SELECT / SP trả dữ liệu)
        public static DataTable Query(string str, params SqlParameter[] sp)
        {
            DataTable dt = new DataTable();
            try
            {
                if (SetupConnection.connection.State == ConnectionState.Closed)
                    SetupConnection.connection.Open();

                SqlCommand sc = new SqlCommand(str, SetupConnection.connection);
                sc.CommandType = str.Contains(" ") ? CommandType.Text : CommandType.StoredProcedure;
                if (sp != null && sp.Length > 0)
                {
                    sc.Parameters.AddRange(sp);
                }
                SqlDataAdapter da = new SqlDataAdapter(sc);
                da.Fill(dt);
                sc.Parameters.Clear();
            }
            finally
            {
                if (SetupConnection.connection.State == ConnectionState.Open)
                    SetupConnection.connection.Close();
            }
            return dt;
        }

        // Thực thi lệnh không cần kết quả trả về (INSERT / UPDATE / DELETE)
        public static void NonQuery(string str, params SqlParameter[] sp)
        {
            try
            {
                if (SetupConnection.connection.State == ConnectionState.Closed)
                    SetupConnection.connection.Open();

                SqlCommand sc = new SqlCommand(str, SetupConnection.connection);
                sc.CommandType = str.Contains(" ") ? CommandType.Text : CommandType.StoredProcedure;

                if (sp != null && sp.Length > 0)
                {
                    sc.Parameters.AddRange(sp);
                }
                sc.ExecuteNonQuery();
                sc.Parameters.Clear();
            }
            finally
            {
                if (SetupConnection.connection.State == ConnectionState.Open)
                    SetupConnection.connection.Close();
            }
        }
    }
}
