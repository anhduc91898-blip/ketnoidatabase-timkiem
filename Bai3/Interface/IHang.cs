using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai3.Interface
{
    internal interface IHang
    {
        bool Them(string maHang, string tenHang, double donGia, string ghiChu);
        bool Sua(string maHang, string tenHang, double donGia, string ghiChu);
        bool Xoa(string maHang);
        DataTable TimKiem(string tuKhoa);
        DataTable LayDanhSach();
    }
}
