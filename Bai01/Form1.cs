using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai01
{
    public partial class Form1 : Form
    {
        // Hàm khởi tạo (Constructor) là nơi đầu tiên được chạy
        public Form1()
        {
            InitializeComponent();

            LogEvent("Constructor (Hàm khởi tạo - Form đang được tạo)");

            this.Load += Form1_Load;
            this.Shown += Form1_Shown;
            this.Activated += Form1_Activated;
            this.Deactivate += Form1_Deactivate;
            this.Resize += Form1_Resize;
            this.FormClosing += Form1_FormClosing;
        }

        private void LogEvent(string eventName)
        {
            string logEntry =  eventName;
            lstEvents.Items.Add(logEntry);
            lstEvents.TopIndex = lstEvents.Items.Count - 1;
        }

        // 2. Các hàm xử lý sự kiện

        private void Form1_Load(object sender, EventArgs e)
        {
            // Sự kiện Load: Xảy ra trước khi form được hiển thị lần đầu tiên.
            LogEvent("Load (Form đang tải dữ liệu...)");
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            // Sự kiện Shown: Xảy ra SAU KHI form đã được vẽ và hiển thị.
            LogEvent("Shown (Form đã hiển thị!)");
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            // Sự kiện Activated: Xảy ra khi form nhận được focus (người dùng click vào).
            LogEvent("Activated (Form được focus)");
        }

        private void Form1_Deactivate(object sender, EventArgs e)
        {
            // Sự kiện Deactivate: Xảy ra khi form mất focus (người dùng click sang cửa sổ khác).
            LogEvent("Deactivate (Form mất focus)");
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            // Sự kiện Resize: Xảy ra khi kích thước form bị thay đổi.
            LogEvent("Resize (Thay đổi kích thước)");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Sự kiện FormClosing: Xảy ra TRƯỚC KHI form đóng lại.
            LogEvent("FormClosing (Form chuẩn bị đóng...)");
            DialogResult result = MessageBox.Show(
                        "Bạn có chắc muốn thoát không?",
                        "Xác nhận đóng",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

            // Kiểm tra xem người dùng đã chọn "No" hay không
            if (result == DialogResult.No)
            {
                e.Cancel = true;

                LogEvent("--- HỦY ĐÓNG FORM ---");
            }
        }

        private void FormCon_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Sự kiện FormClosed: Xảy ra SAU KHI form đã bị đóng và hủy
            LogEvent("FormClosed (Form con đã bị hủy hoàn toàn)\n");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form form_Con = new Form();
            LogEvent("Form con vừa được sinh ra\n");
            form_Con.FormClosed += new FormClosedEventHandler(FormCon_FormClosed);
            form_Con.Show();
        }
    }
}
