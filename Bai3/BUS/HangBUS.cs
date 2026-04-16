using System.Data;

public class HangBUS
{
    private HangDAL dal = new HangDAL();

    public bool Them(string ma, string ten, double gia, string ghichu)
    {
        if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            return false;

        return dal.Them(ma, ten, gia, ghichu);
    }

    public bool Sua(string ma, string ten, double gia, string ghichu)
    {
        return dal.Sua(ma, ten, gia, ghichu);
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