using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rd= new Random();   
            this.BackColor = Color.FromArgb(rd.Next(256), rd.Next(256), rd.Next(256));   
        }
        private void CenterButton()
        {
            int formWidth = this.ClientSize.Width;
            int formHeight = this.ClientSize.Height;

            int buttonWidth = button1.Width;
            int buttonHeight = button1.Height;

            int newX = (formWidth - buttonWidth) / 2;
            int newY = (formHeight - buttonHeight) / 2;

            button1.Location = new Point(newX, newY);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CenterButton(); 
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            CenterButton();
        }
    }
}
