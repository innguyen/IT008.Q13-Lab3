using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace lab4
{
    public partial class Form1 : Form
    {
        Graphics g;
        Random rd= new Random();
        int x=100, y=100;
        Color color;
        string text1 = "Paint event";
        Font font = new Font("Verdana", 14, FontStyle.Bold);
        SizeF textSize;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
        }
        private void change(object sender, EventArgs e)
        {
            x = rd.Next(0, this.Size.Width - (int)textSize.Width);
            y = rd.Next(0, this.Size.Height - (int)textSize.Height);
            color = Color.FromArgb(rd.Next(256), rd.Next(256), rd.Next(256));
            Invalidate();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            change(sender, e);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            change(sender, e);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            textSize = g.MeasureString(text1, font);
            using (Brush brush = new SolidBrush(color))
            {
                SizeF sz = g.MeasureString(text1, font);
                g.DrawString(text1, font, brush,x,y);
            }
        }
    }
}
