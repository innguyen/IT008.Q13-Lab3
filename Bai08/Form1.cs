using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bai08
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // ====== HÀM KIỂM TRA ĐẦY ĐỦ DỮ LIỆU ======
        private bool KiemTraThongTin()
        {
            if (txtSoTK.Text == "" || txtTen.Text == "" || txtDiaChi.Text == "" || txtSoTien.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        // ====== TÌM ITEM THEO SỐ TÀI KHOẢN ======
        private ListViewItem TimTheoSoTK(string soTK)
        {
            foreach (ListViewItem item in listView1.Items)
            {
                if (item.SubItems[1].Text == soTK)
                    return item;
            }
            return null;
        }

        // ====== CẬP NHẬT LẠI SỐ THỨ TỰ ======
        private void CapNhatSTT()
        {
            for (int i = 0; i < listView1.Items.Count; i++)
            {
                listView1.Items[i].SubItems[0].Text = (i + 1).ToString();
            }
        }

        // ========== NÚT THÊM / CẬP NHẬT ==========
        private void btnThemCapNhat_Click(object sender, EventArgs e)
        {
            if (!KiemTraThongTin())
                return;

            string soTK = txtSoTK.Text;
            string ten = txtTen.Text;
            string diachi = txtDiaChi.Text;
            int soTienMoi = int.Parse(txtSoTien.Text);

            ListViewItem item = TimTheoSoTK(soTK);

            if (item == null)
            {
                // ====== THÊM MỚI ======
                ListViewItem newItem = new ListViewItem((listView1.Items.Count + 1).ToString());
                newItem.SubItems.Add(soTK);
                newItem.SubItems.Add(ten);
                newItem.SubItems.Add(diachi);
                newItem.SubItems.Add(soTienMoi.ToString());

                listView1.Items.Add(newItem);

                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo");
            }
            else
            {
                // ====== CẬP NHẬT (CỘNG DỒN TIỀN) ======
                int soTienCu = int.Parse(item.SubItems[4].Text);
                int tongTien = soTienCu + soTienMoi;

                item.SubItems[2].Text = ten;
                item.SubItems[3].Text = diachi;
                item.SubItems[4].Text = tongTien.ToString();

                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo");
            }

            CapNhatSTT();
        }

        // ========== NÚT XÓA ==========
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string soTK = txtSoTK.Text;
            if (soTK == "")
            {
                MessageBox.Show("Vui lòng nhập số tài khoản cần xóa!");
                return;
            }

            ListViewItem item = TimTheoSoTK(soTK);

            if (item == null)
            {
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.Yes)
            {
                listView1.Items.Remove(item);
                CapNhatSTT();
                MessageBox.Show("Xóa tài khoản thành công!", "Thông báo");
            }
        }

        // ========== CLICK VÀO LISTVIEW -> ĐỔ LÊN Ô NHẬP ==========
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            ListViewItem item = listView1.SelectedItems[0];

            txtSoTK.Text = item.SubItems[1].Text;
            txtTen.Text = item.SubItems[2].Text;
            txtDiaChi.Text = item.SubItems[3].Text;
            txtSoTien.Text = item.SubItems[4].Text;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }


    }

}
