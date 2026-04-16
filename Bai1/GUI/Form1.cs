using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Bai1.GUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string connStr = "Data Source=DESKTOP-ATBA1HS;Initial Catalog=QLBanHang;Integrated Security=True";
           

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnDangNhap_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open(); // thử kết nối

                    // Nếu chỉ cần kiểm tra kết nối:
                    MessageBox.Show("Kết nối thành công!", "Thông báo");

                    // Nếu muốn kiểm tra tài khoản trong DB:
                    string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE Username=@user AND Password=@pass";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@user", txtUser.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPass.Text);

                    int result = (int)cmd.ExecuteScalar();

                    if (result > 0)
                    {
                        MessageBox.Show("Đăng nhập thành công!", "OK");

                    }
                    else
                    {
                        MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối không thành công!\n" + ex.Message);
            }
        }

        

        private void txtPass_TextChanged(object sender, EventArgs e)
        {

        }
    }
}