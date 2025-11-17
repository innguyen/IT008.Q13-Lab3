using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai07
{
    public partial class Form1 : Form
    {
        // --- Định nghĩa các trạng thái màu sắc của ghế ---
        private readonly Color COLOR_AVAILABLE = Color.White;  
        private readonly Color COLOR_SELECTED = Color.Blue;    
        private readonly Color COLOR_SOLD = Color.Yellow;      

        // --- Danh sách để quản lý tất cả các nút ghế ---
        private List<Button> seatButtons;

        public Form1()
        {
            InitializeComponent();
        }

        // --- Hàm chạy khi Form được tải lên lần đầu ---
        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Thêm tất cả các nút ghế vào một danh sách (List)
            seatButtons = new List<Button>
            {
                btn1, btn2, btn3, btn4, btn5,
                btn6, btn7, btn8, btn9, btn10,
                btn11, btn12, btn13, btn14, btn15
            };
            txtThanhTien.Text = "0";
            txtThanhTien.ReadOnly = true; 
            txtThanhTien.TextAlign = HorizontalAlignment.Right; 
        }

        // --- 1. HÀM XỬ LÝ KHI CLICK VÀO MỘT GHẾ ---
        private void btnSeat_Click(object sender, EventArgs e)
        {
            // Lấy chính xác nút ghế vừa được nhấn
            Button clickedSeat = (Button)sender;

            // Kiểm tra màu hiện tại của ghế để quyết định hành động
            if (clickedSeat.BackColor == COLOR_AVAILABLE)
            {
                // Nếu là TRẮNG (Trống) -> Đổi sang XANH (Đang chọn)
                clickedSeat.BackColor = COLOR_SELECTED;
            }
            else if (clickedSeat.BackColor == COLOR_SELECTED)
            {
                // Nếu là XANH (Đang chọn) -> Đổi về TRẮNG (Trống)
                clickedSeat.BackColor = COLOR_AVAILABLE;
            }
            else if (clickedSeat.BackColor == COLOR_SOLD)
            {
                // Nếu là VÀNG (Đã bán) -> Hiển thị thông báo
                MessageBox.Show(
                    "Vị trí này đã được bán.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // --- 2. HÀM XỬ LÝ NÚT "CHỌN" ---
        private void btnChon_Click(object sender, EventArgs e)
        {
            double tongTienGiaoDich = 0;

            // Duyệt qua tất cả các ghế
            foreach (Button seat in seatButtons)
            {
                // Nếu ghế nào đang được chọn (màu XANH)
                if (seat.BackColor == COLOR_SELECTED)
                {
                    // 1. Đổi màu ghế sang VÀNG (Đã bán)
                    seat.BackColor = COLOR_SOLD;

                    // 2. Cộng tiền vé của ghế đó vào tổng tiền
                    tongTienGiaoDich += GetSeatPrice(seat);
                }
            }

            // 3. Hiển thị tổng tiền của giao dịch này lên TextBox
            // (Dùng "N0" để định dạng số có dấu phẩy, ví dụ: 6,500)
            txtThanhTien.Text = tongTienGiaoDich.ToString("N0");
        }

        // --- 3. HÀM XỬ LÝ NÚT "HỦY BỎ" ---
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            // Duyệt qua tất cả các ghế
            foreach (Button seat in seatButtons)
            {
                // Nếu ghế nào đang được chọn (màu XANH)
                if (seat.BackColor == COLOR_SELECTED)
                {
                    // Đổi màu trở lại TRẮNG (Trống)
                    seat.BackColor = COLOR_AVAILABLE;
                }
            }

            // Đưa tiền về 0
            txtThanhTien.Text = "0";
        }

        // --- 4. HÀM XỬ LÝ NÚT "KẾT THÚC" ---
        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            // Đóng ứng dụng
            this.Close();
        }

        // --- HÀM PHỤ: LẤY GIÁ VÉ DỰA TRÊN NÚT GHẾ ---
        private double GetSeatPrice(Button seat)
        {
            // Lấy số ghế từ tên của nút (ví dụ: Text "1", "2", ...)
            int seatNumber = int.Parse(seat.Text);

            // Trả về giá tiền theo quy định
            if (seatNumber >= 1 && seatNumber <= 5)
            {
                return 5000; // Lô A
            }
            else if (seatNumber >= 6 && seatNumber <= 10)
            {
                return 6500; // Lô B
            }
            else // (seatNumber >= 11 && seatNumber <= 15)
            {
                return 8000; // Lô C
            }
        }
    }
}
