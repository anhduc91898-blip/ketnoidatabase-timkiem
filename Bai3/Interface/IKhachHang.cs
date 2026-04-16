using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3.Interface
{
    internal interface IKhachHang
    {
        bool Them(string maKH, string tenKH, string sdt, string ghiChu);
        bool Sua(string maKH, string tenKH, string sdt, string ghiChu);
        bool Xoa(string maKH);
        DataTable TimKiem(string tuKhoa);
        DataTable LayDanhSach();
    }
}
