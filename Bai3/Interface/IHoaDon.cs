using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3.Interface
{
    internal interface IHoaDon
    {
        bool Them(string maHD, string maKH, DateTime ngayHD, string ghiChu);
        bool Sua(string maHD, string maKH, DateTime ngayHD, string ghiChu);
        bool Xoa(string maHD);
        DataTable TimKiem(string tuKhoa);
        DataTable LayDanhSach();
    }
}
