using Bai3.Interface;
using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using Bai3.DAL;


public class HoaDonDAL : IHoaDon
{
    DBConnection db = new DBConnection();

    public bool Them(string maHD, string maKH, DateTime ngayHD, string ghiChu)
    {
        string sql = "INSERT INTO HoaDon VALUES(@ma,@makh,@ngay,@ghichu)";
        SqlCommand cmd = new SqlCommand(sql, db.GetConnection());

        cmd.Parameters.AddWithValue("@ma", maHD);
        cmd.Parameters.AddWithValue("@makh", maKH);
        cmd.Parameters.AddWithValue("@ngay", ngayHD);
        cmd.Parameters.AddWithValue("@ghichu", ghiChu);

        db.OpenConnection();
        int result = cmd.ExecuteNonQuery();
        db.CloseConnection();

        return result > 0;
    }

    public bool Sua(string maHD, string maKH, DateTime ngayHD, string ghiChu)
    {
        string sql = "UPDATE HoaDon SET maKH=@makh, ngayHD=@ngay, ghichu=@ghichu WHERE maHD=@ma";
        SqlCommand cmd = new SqlCommand(sql, db.GetConnection());

        cmd.Parameters.AddWithValue("@ma", maHD);
        cmd.Parameters.AddWithValue("@makh", maKH);
        cmd.Parameters.AddWithValue("@ngay", ngayHD);
        cmd.Parameters.AddWithValue("@ghichu", ghiChu);

        db.OpenConnection();
        int result = cmd.ExecuteNonQuery();
        db.CloseConnection();

        return result > 0;
    }

    public bool Xoa(string maHD)
    {
        string sql = "DELETE FROM HoaDon WHERE maHD=@ma";
        SqlCommand cmd = new SqlCommand(sql, db.GetConnection());

        cmd.Parameters.AddWithValue("@ma", maHD);

        db.OpenConnection();
        int result = cmd.ExecuteNonQuery();
        db.CloseConnection();

        return result > 0;
    }

    public DataTable TimKiem(string tuKhoa)
    {
        string sql = "SELECT * FROM HoaDon WHERE maHD LIKE @tk";
        SqlDataAdapter da = new SqlDataAdapter(sql, db.GetConnection());
        da.SelectCommand.Parameters.AddWithValue("@tk", "%" + tuKhoa + "%");

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }

    public DataTable LayDanhSach()
    {
        string sql = "SELECT * FROM HoaDon";
        SqlDataAdapter da = new SqlDataAdapter(sql, db.GetConnection());

        DataTable dt = new DataTable();
        da.Fill(dt);
        return dt;
    }
}