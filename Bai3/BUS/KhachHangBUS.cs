using System.Data;

public class KhachHangBUS
{
    private KhachHangDAL dal = new KhachHangDAL();

    public bool Them(string ma, string ten, string sdt, string ghichu)
    {
        if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten))
            return false;

        return dal.Them(ma, ten, sdt, ghichu);
    }

    public bool Sua(string ma, string ten, string sdt, string ghichu)
    {
        return dal.Sua(ma, ten, sdt, ghichu);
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