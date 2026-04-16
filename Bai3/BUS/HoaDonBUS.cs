using System;
using System.Data;

public class HoaDonBUS
{
    private HoaDonDAL dal = new HoaDonDAL();

    public bool Them(string ma, string makh, DateTime ngay, string ghichu)
    {
        return dal.Them(ma, makh, ngay, ghichu);
    }

    public bool Sua(string ma, string makh, DateTime ngay, string ghichu)
    {
        return dal.Sua(ma, makh, ngay, ghichu);
    }

    public bool Xoa(string ma)
    {
        return dal.Xoa(ma);
    }

    public DataTable TimKiem(string tk)
    {
        return dal.TimKiem(tk);
    }

    public DataTable LayDanhSach()
    {
        return dal.LayDanhSach();
    }
}