namespace Bai05
{
    partial class form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.a = new System.Windows.Forms.TextBox();
            this.b = new System.Windows.Forms.TextBox();
            this.result = new System.Windows.Forms.TextBox();
            this.cong = new System.Windows.Forms.Button();
            this.tru = new System.Windows.Forms.Button();
            this.nhan = new System.Windows.Forms.Button();
            this.chia = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // a
            // 
            this.a.Location = new System.Drawing.Point(135, 21);
            this.a.Name = "a";
            this.a.Size = new System.Drawing.Size(318, 26);
            this.a.TabIndex = 0;
            // 
            // b
            // 
            this.b.Location = new System.Drawing.Point(135, 91);
            this.b.Name = "b";
            this.b.Size = new System.Drawing.Size(318, 26);
            this.b.TabIndex = 1;
            // 
            // result
            // 
            this.result.Location = new System.Drawing.Point(135, 281);
            this.result.Name = "result";
            this.result.Size = new System.Drawing.Size(318, 26);
            this.result.TabIndex = 2;
            // 
            // cong
            // 
            this.cong.Location = new System.Drawing.Point(117, 169);
            this.cong.Margin = new System.Windows.Forms.Padding(5);
            this.cong.Name = "cong";
            this.cong.Size = new System.Drawing.Size(75, 46);
            this.cong.TabIndex = 3;
            this.cong.Text = "+";
            this.cong.UseVisualStyleBackColor = true;
            this.cong.Click += new System.EventHandler(this.button1_Click);
            // 
            // tru
            // 
            this.tru.Location = new System.Drawing.Point(215, 169);
            this.tru.Name = "tru";
            this.tru.Size = new System.Drawing.Size(75, 46);
            this.tru.TabIndex = 4;
            this.tru.Text = "-";
            this.tru.UseVisualStyleBackColor = true;
            this.tru.Click += new System.EventHandler(this.button2_Click);
            // 
            // nhan
            // 
            this.nhan.Location = new System.Drawing.Point(315, 169);
            this.nhan.Name = "nhan";
            this.nhan.Size = new System.Drawing.Size(75, 46);
            this.nhan.TabIndex = 5;
            this.nhan.Text = "x";
            this.nhan.UseVisualStyleBackColor = true;
            this.nhan.Click += new System.EventHandler(this.button3_Click);
            // 
            // chia
            // 
            this.chia.Location = new System.Drawing.Point(419, 169);
            this.chia.Name = "chia";
            this.chia.Size = new System.Drawing.Size(75, 46);
            this.chia.TabIndex = 6;
            this.chia.Text = "/";
            this.chia.UseVisualStyleBackColor = true;
            this.chia.Click += new System.EventHandler(this.button4_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(51, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 20);
            this.label1.TabIndex = 7;
            this.label1.Text = "Number 1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(51, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 20);
            this.label2.TabIndex = 8;
            this.label2.Text = "Number 2";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(67, 281);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 20);
            this.label3.TabIndex = 9;
            this.label3.Text = "Answer";
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.a);
            this.panel1.Controls.Add(this.result);
            this.panel1.Controls.Add(this.cong);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.chia);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.nhan);
            this.panel1.Controls.Add(this.b);
            this.panel1.Controls.Add(this.tru);
            this.panel1.Location = new System.Drawing.Point(138, 74);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(568, 336);
            this.panel1.TabIndex = 10;
            // 
            // form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Name = "form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.b_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox a;
        private System.Windows.Forms.TextBox b;
        private System.Windows.Forms.TextBox result;
        private System.Windows.Forms.Button cong;
        private System.Windows.Forms.Button tru;
        private System.Windows.Forms.Button nhan;
        private System.Windows.Forms.Button chia;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
    }
}

