using Bai3.DAL;
using Bai3.Interface;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;


public class HangDAL : IHang
{
    DBConnection db = new DBConnection();

    public bool Them(string maHang, string tenHang, double donGia, string ghiChu)
    {
        string sql = "INSERT INTO Hang VALUES(@ma,@ten,@gia,@ghichu)";
        SqlCommand cmd = new SqlCommand(sql, db.GetConnection());
        cmd.Parameters.AddWithValue("@ma", maHang);
        cmd.Parameters.AddWithValue("@ten", tenHang);
        cmd.Parameters.AddWithValue("@gia", donGia);
        cmd.Parameters.AddWithValue("@ghichu", ghiChu);

        db.OpenConnection();
        int result = cmd.ExecuteNonQuery();
        db.CloseConnection();

        return result > 0;
    }

    public bool Sua(string maHang, string tenHang, double donGia, string ghiChu)
    {
        string sql = "UPDATE Hang SET tenhang=@ten, dongia=@gia, ghichu=@ghichu WHERE mahang=@ma";
        SqlCommand cmd = new SqlCommand(sql, db.GetConnection());
        cmd.Parameters.AddWithValue("@ma", maHang);
        cmd.Parameters.AddWithValue("@ten", tenHang);
        cmd.Parameters.AddWithValue("@gia", donGia);
        cmd.Parameters.AddWithValue("@ghichu", ghiChu);

        db.OpenConnection();
        int result = cmd.ExecuteNonQuery();
        db.CloseConnection();

        return result > 0;
    }

    public bool Xoa(string maHang)
    {
        string sql = "DELETE FROM Hang WHERE mahang=@ma";
        SqlCommand cmd = new SqlCommand(sql, db.GetConnection());
        cmd.Parameters.AddWithValue("@ma", maHang);

        db.OpenConnection();
        int result = cmd.ExecuteNonQuery();
        db.CloseConnection();

        return result > 0;
    }

    public DataTable TimKiem(string tuKhoa)
    {
        string sql = "SELECT * FROM Hang WHERE tenhang LIKE @tk";
        SqlDataAdapter da = new SqlDataAdapter(sql, db.GetConnection());
        da.SelectCommand.Parameters.AddWithValue("@tk", "%" + tuKhoa + "%");

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public DataTable LayDanhSach()
    {
        string sql = "SELECT * FROM Hang";
        SqlDataAdapter da = new SqlDataAdapter(sql, db.GetConnection());

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }
}