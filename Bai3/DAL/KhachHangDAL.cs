using Bai3.Interface;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using Bai3.DAL;

public class KhachHangDAL : IKhachHang
{
    DBConnection db = new DBConnection();

    public bool Them(string maKH, string tenKH, string sdt, string ghiChu)
    {
        string sql = "INSERT INTO KhachHang VALUES(@ma,@ten,@sdt,@ghichu)";
        SqlCommand cmd = new SqlCommand(sql, db.GetConnection());
        cmd.Parameters.AddWithValue("@ma", maKH);
        cmd.Parameters.AddWithValue("@ten", tenKH);
        cmd.Parameters.AddWithValue("@sdt", sdt);
        cmd.Parameters.AddWithValue("@ghichu", ghiChu);

        db.OpenConnection();
        int result = cmd.ExecuteNonQuery();
        db.CloseConnection();

        return result > 0;
    }

    public bool Sua(string maKH, string tenKH, string sdt, string ghiChu)
    {
        string sql = "UPDATE KhachHang SET tenKH=@ten, sdt=@sdt, ghichu=@ghichu WHERE maKH=@ma";
        SqlCommand cmd = new SqlCommand(sql, db.GetConnection());

        cmd.Parameters.AddWithValue("@ma", maKH);
        cmd.Parameters.AddWithValue("@ten", tenKH);
        cmd.Parameters.AddWithValue("@sdt", sdt);
        cmd.Parameters.AddWithValue("@ghichu", ghiChu);

        db.OpenConnection();
        int result = cmd.ExecuteNonQuery();
        db.CloseConnection();

        return result > 0;
    }

    public bool Xoa(string maKH)
    {
        string sql = "DELETE FROM KhachHang WHERE maKH=@ma";
        SqlCommand cmd = new SqlCommand(sql, db.GetConnection());
        cmd.Parameters.AddWithValue("@ma", maKH);

        db.OpenConnection();
        int result = cmd.ExecuteNonQuery();
        db.CloseConnection();

        return result > 0;
    }

    public DataTable TimKiem(string tuKhoa)
    {
        string sql = "SELECT * FROM KhachHang WHERE tenKH LIKE @tk";
        SqlDataAdapter da = new SqlDataAdapter(sql, db.GetConnection());
        da.SelectCommand.Parameters.AddWithValue("@tk", "%" + tuKhoa + "%");

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public DataTable LayDanhSach()
    {
        string sql = "SELECT * FROM KhachHang";
        SqlDataAdapter da = new SqlDataAdapter(sql, db.GetConnection());

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }
}