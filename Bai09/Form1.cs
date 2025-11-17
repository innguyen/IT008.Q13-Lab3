using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace Bai09
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- HÀM CHẠY KHI FORM ĐƯỢC MỞ LÊN ---
        private void Form1_Load(object sender, EventArgs e)
        {
            lstDaChon.SelectionMode = SelectionMode.MultiExtended;
            lstMonHoc.SelectionMode = SelectionMode.MultiExtended;
        }

        // --- HÀM PHỤ: Di chuyển các item được chọn từ ListBox này sang ListBox kia ---
        private void MoveSelectedItems(ListBox source, ListBox destination)
        {
            // Cần một List tạm để giữ các item
            List<object> itemsToMove = new List<object>();
            foreach (object item in source.SelectedItems)
            {
                itemsToMove.Add(item);
            }

            // Di chuyển
            foreach (object item in itemsToMove)
            {
                destination.Items.Add(item); // Thêm qua bên kia
                source.Items.Remove(item);     // Xóa bên này
            }
        }

        // --- 1. SỰ KIỆN NÚT ">" (Chọn môn) ---
        private void btnChon_Click(object sender, EventArgs e)
        {
            MoveSelectedItems(lstMonHoc, lstDaChon);
        }

        // --- 2. SỰ KIỆN NÚT "<" (Bỏ chọn môn) ---
        private void btnBoChon_Click(object sender, EventArgs e)
        {
            MoveSelectedItems(lstDaChon, lstMonHoc);
        }

        // --- 3. SỰ KIỆN NÚT "LƯU THÔNG TIN" ---
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            // 2. Lấy Giới Tính
            string gioiTinh = "";
            if (chkNam.Checked && chkNu.Checked) // Nếu chọn cả hai
            {
                MessageBox.Show("Không thể chọn cả 'Nam' và 'Nữ' cùng lúc!");
                return; // Dừng, không lưu
            }
            else if (chkNam.Checked) // Nếu chỉ chọn Nam
            {
                gioiTinh = "Nam";
            }
            else if (chkNu.Checked) // Nếu chỉ chọn Nữ
            {
                gioiTinh = "Nữ";
            }

            string soMon = lstDaChon.Items.Count.ToString();

            ListViewItem newItem = new ListViewItem(txtMSSV.Text); // Cột 1: MSSV
            newItem.SubItems.Add(txtHoTen.Text);               // Cột 2: Họ Tên
            newItem.SubItems.Add(cmbChuyenNganh.Text);         // Cột 3: Chuyên Ngành
            newItem.SubItems.Add(gioiTinh);                    // Cột 4: Giới Tính
            newItem.SubItems.Add(soMon);                       // Cột 5: Số Môn

            // 5. Thêm dòng mới vào ListView
            lvSinhVien.Items.Add(newItem);

            // 6. Xóa dữ liệu trên Form sau khi lưu
            btnXoaChon_Click(sender, e); // Gọi lại hàm "Xóa Chọn" để dọn dẹp form
        }

        // --- 4. SỰ KIỆN NÚT "XÓA CHỌN" (Dọn dẹp Form) ---
        private void btnXoaChon_Click(object sender, EventArgs e)
        {
            txtMSSV.Text = "";
            txtHoTen.Text = "";

            // Reset ComboBox
            if (cmbChuyenNganh.Items.Count > 0)
                cmbChuyenNganh.SelectedIndex = 0;

            chkNam.Checked = false;
            chkNu.Checked = false; // (Lỗi sai thứ 2 là chkNam.Checked = false;)

            // Chuyển tất cả các môn đã chọn (phải) về lại danh sách gốc (trái)
            // Cần duyệt ngược
            for (int i = lstDaChon.Items.Count - 1; i >= 0; i--)
            {
                object item = lstDaChon.Items[i];
                lstMonHoc.Items.Add(item);
                lstDaChon.Items.Remove(item);
            }

            txtMSSV.Focus();
        }

        private void lvSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chkNam_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNam.Checked)
            {
                chkNu.Checked = false;
            }
        }

        private void chkNu_CheckedChanged(object sender, EventArgs e)
        {
            if (chkNu.Checked)
            {
                chkNam.Checked = false;
            }
        }
    }
}
