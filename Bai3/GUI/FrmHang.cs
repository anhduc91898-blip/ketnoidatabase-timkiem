using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3.GUI
{
    public partial class FrmHang : Form
    {
        HangBUS bus = new HangBUS();
        public FrmHang()
        {
            InitializeComponent();
        }

        private void FrmHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        void LoadData()
        {
            dgvHang.DataSource = bus.LayDanhSach();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            bool kq = bus.Them(
            txtMa.Text,
            txtTen.Text,
            double.Parse(txtGia.Text),
            txtGhiChu.Text
        );

            MessageBox.Show(kq ? "Thêm thành công" : "Thêm thất bại");
            LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            bool kq = bus.Sua(
            txtMa.Text,
            txtTen.Text,
            double.Parse(txtGia.Text),
            txtGhiChu.Text
        );

            MessageBox.Show(kq ? "Sửa thành công" : "Sửa thất bại");
            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            bool kq = bus.Xoa(txtMa.Text);
            MessageBox.Show(kq ? "Xóa thành công" : "Xóa thất bại");
            LoadData();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            dgvHang.DataSource = bus.TimKiem(txtTim.Text);
        }

        private void dgvHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHang.Rows[e.RowIndex];

                txtMa.Text = row.Cells["mahang"].Value.ToString();
                txtTen.Text = row.Cells["tenhang"].Value.ToString();
                txtGia.Text = row.Cells["dongia"].Value.ToString();
                txtGhiChu.Text = row.Cells["ghichu"].Value.ToString();
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
