using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai05
{
    public partial class form1 : Form
    {
        public form1()
        {
            InitializeComponent();
        }

        private void b_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            float kq = float.Parse(a.Text)+float.Parse(b.Text);
            result.Text = kq.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            float kq = float.Parse(a.Text) - float.Parse(b.Text);
            result.Text = kq.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            float kq = float.Parse(a.Text) * float.Parse(b.Text);
            result.Text = kq.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if(float.Parse(b.Text)==0)
            { 
                MessageBox.Show("lỗi chia cho 0!!");
                return;
            }
            
            float kq = float.Parse(a.Text) / float.Parse(b.Text);
            result.Text = kq.ToString();
        }
        private void Center()
        {
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

            int buttonWidth = panel1.Width;
            int buttonHeight = panel1.Height;

            int newX = (formWidth - buttonWidth) / 2;
            int newY = (formHeight - buttonHeight) / 2;

            panel1.Location = new Point(newX, newY);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Center();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            Center();
        }
    }
}
