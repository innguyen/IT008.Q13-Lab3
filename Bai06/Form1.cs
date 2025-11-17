using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai06
{
    public partial class Form1 : Form
    {
        // Biến để lưu trữ toán hạng đầu tiên và phép toán
        private double operand1 = 0;
        private string operation = "";

        // Cờ (flag) để kiểm tra xem một phép toán vừa được nhấn hay không
        // (giúp xóa màn hình khi nhập số thứ hai)
        private bool isOperationClicked = false;

        // Biến lưu trữ bộ nhớ
        private double memoryStore = 0;

        public Form1()
        {
            InitializeComponent();
            // Khởi tạo giá trị ban đầu
            displayTextBox.Text = "0";
        }

        private void Center()
        {
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

            int buttonWidth = tblp2.Width;
            int buttonHeight = tblp2.Height;

            int newX = (formWidth - buttonWidth) / 2;
            int newY = (formHeight - buttonHeight) / 2;

            tblp2.Location = new Point(newX, newY);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Center();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            Center();
        }
        // 1. HÀM XỬ LÝ CHO CÁC NÚT SỐ (0-9 và .)
        private void btnNumber_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            string buttonText = button.Text;

            // Xử lý nút "."
            if (buttonText == ".")
            {
                // Chỉ thêm dấu "." nếu chưa có
                if (!displayTextBox.Text.Contains("."))
                {
                    displayTextBox.Text += ".";
                }
            }
            else // Xử lý các nút số 0-9
            {
                // Nếu hiển thị là "0" hoặc một phép toán vừa được nhấp
                // thì thay thế số "0" bằng số mới
                if (displayTextBox.Text == "0" || isOperationClicked)
                {
                    displayTextBox.Text = buttonText;
                }
                else // Ngược lại, nối thêm số vào cuối
                {
                    displayTextBox.Text += buttonText;
                }
            }

            // Đặt lại cờ sau khi người dùng bắt đầu nhập số mới
            isOperationClicked = false;
        }

        // 2. HÀM XỬ LÝ CHO CÁC NÚT PHÉP TOÁN (+, -, *, /)
        private void btnOperation_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            // Chỉ thực hiện nếu có một phép toán chưa được tính
            if (!string.IsNullOrEmpty(operation) && !isOperationClicked)
            {
                // Tự động nhấn "=" nếu người dùng nhấn 5 + 3 +
                btnEquals.PerformClick();
            }

            // Lưu lại toán hạng đầu tiên và phép toán
            operand1 = double.Parse(displayTextBox.Text);
            operation = button.Text;
            isOperationClicked = true;
        }

        // 3. HÀM XỬ LÝ NÚT "="
        private void btnEquals_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(operation))
                return;

            double operand2 = double.Parse(displayTextBox.Text);
            double result = 0;

            try
            {
                switch (operation)
                {
                    case "+":
                        result = operand1 + operand2;
                        break;
                    case "-":
                        result = operand1 - operand2;
                        break;
                    case "x": 
                        result = operand1 * operand2;
                        break;
                    case "/":
                        if (operand2 == 0)
                        {
                            MessageBox.Show("Cannot divide by zero.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        result = operand1 / operand2;
                        break;
                }

                // Hiển thị kết quả và reset
                displayTextBox.Text = result.ToString();
                operation = ""; // Xóa phép toán để chờ phép toán mới
                isOperationClicked = true; // Sẵn sàng cho phép tính mới
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tính toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnC_Click(sender, e); // Reset máy tính nếu có lỗi
            }
        }

        // 4. HÀM XỬ LÝ CHO CÁC NÚT CHỨC NĂNG

        // Nút 'C' (Clear All)
        private void btnC_Click(object sender, EventArgs e)
        {
            displayTextBox.Text = "0";
            operand1 = 0;
            operation = "";
            isOperationClicked = false;
        }

        // Nút 'CE' (Clear Entry)
        private void btnCE_Click(object sender, EventArgs e)
        {
            // Chỉ xóa nội dung đang nhập hiện tại
            displayTextBox.Text = "0";
        }

        // Nút 'Backspace'
        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (displayTextBox.Text.Length > 0)
            {
                displayTextBox.Text = displayTextBox.Text.Substring(0, displayTextBox.Text.Length - 1);
            }

            // Nếu xóa hết, quay về "0"
            if (displayTextBox.Text == "" || displayTextBox.Text == "-")
            {
                displayTextBox.Text = "0";
            }
        }

        // Nút '+/-' (Đổi dấu)
        private void btnPlusMinus_Click(object sender, EventArgs e)
        {
            if (displayTextBox.Text != "0")
            {
                double value = double.Parse(displayTextBox.Text);
                value *= -1;
                displayTextBox.Text = value.ToString();
            }
        }

        // Nút 'sqrt' (Căn bậc hai)
        private void btnSqrt_Click(object sender, EventArgs e)
        {
            double value = double.Parse(displayTextBox.Text);
            if (value >= 0)
            {
                displayTextBox.Text = Math.Sqrt(value).ToString();
            }
            else
            {
                MessageBox.Show("Invalid input for square root.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            isOperationClicked = true;
        }

        // Nút '1/x' (Nghịch đảo)
        private void btnReciprocal_Click(object sender, EventArgs e)
        {
            double value = double.Parse(displayTextBox.Text);

            if (value == 0)
            {
                MessageBox.Show("Cannot divide by zero.",
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }

            double result = 1.0 / value;
            displayTextBox.Text = result.ToString();

            // Sau phép tính, chuẩn bị cho input mới
            isOperationClicked = true;
        }

        // Nút '%' (Phần trăm)
        private void btnPercent_Click(object sender, EventArgs e)
        {
            double value = double.Parse(displayTextBox.Text);

            if (string.IsNullOrEmpty(operation))
            {
                displayTextBox.Text = (value / 100.0).ToString();
                isOperationClicked = true;
                return;
            }

            double percentValue = operand1 * (value / 100.0);
            displayTextBox.Text = percentValue.ToString();
            isOperationClicked = true;
        }

        // 5. HÀM XỬ LÝ CHO CÁC NÚT BỘ NHỚ

        // 'MC' (Memory Clear)
        private void btnMC_Click(object sender, EventArgs e)
        {
            memoryStore = 0;
        }

        // 'MR' (Memory Recall)
        private void btnMR_Click(object sender, EventArgs e)
        {
            displayTextBox.Text = memoryStore.ToString();
            isOperationClicked = true; // Tải từ bộ nhớ được coi là một mục nhập mới
        }

        // 'MS' (Memory Store)
        private void btnMS_Click(object sender, EventArgs e)
        {
            memoryStore = double.Parse(displayTextBox.Text);
        }

        // 'M+' (Memory Add)
        private void btnMPlus_Click(object sender, EventArgs e)
        {
            memoryStore += double.Parse(displayTextBox.Text);
        }
    }
}
