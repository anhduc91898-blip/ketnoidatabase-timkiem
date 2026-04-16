using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3.DAL
{
    internal class DBConnection
    {
        // Thuộc tính chuỗi kết nối
        private string server = "DESKTOP-ATBA1HS";      // Ví dụ: DESKTOP-ABC\\SQLEXPRESS
        private string database = "QLBanHang";          // Ví dụ: QLBanHang
        private string username = "anhduc";             // SQL Login
        private string password = "123456";             // Mật khẩu

        private SqlConnection conn;

        // Constructor
        public DBConnection()
        {
            string connectionString = $"Server={server};Database={database};User Id={username};Password={password};";
            conn = new SqlConnection(connectionString);
        }

        // Mở kết nối
        public bool OpenConnection()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // Đóng kết nối
        public void CloseConnection()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }

        // Lấy connection (dùng cho query)
        public SqlConnection GetConnection()
        {
            return conn;
        }
    }
}
