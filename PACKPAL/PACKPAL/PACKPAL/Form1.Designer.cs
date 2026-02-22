namespace PACKPAL
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel2 = new Panel();
            label2 = new Label();
            label1 = new Label();
            Two = new TextBox();
            listBox1 = new ListBox();
            button1 = new Button();
            label5 = new Label();
            label4 = new Label();
            label6 = new Label();
            button2 = new Button();
            button3 = new Button();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.InactiveCaption;
            panel1.Location = new Point(0, 385);
            panel1.Name = "panel1";
            panel1.Size = new Size(375, 83);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.InactiveCaption;
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(0, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(375, 100);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Small", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(87, 66);
            label2.Name = "label2";
            label2.Size = new Size(189, 19);
            label2.TabIndex = 2;
            label2.Text = "Never forget what to bring!";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(67, 17);
            label1.Name = "label1";
            label1.Size = new Size(243, 57);
            label1.TabIndex = 0;
            label1.Text = "PackPal";
            // 
            // Two
            // 
            Two.Location = new Point(172, 131);
            Two.Name = "Two";
            Two.Size = new Size(178, 23);
            Two.TabIndex = 3;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(172, 166);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(178, 109);
            listBox1.TabIndex = 4;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.Location = new Point(87, 300);
            button1.Name = "button1";
            button1.Size = new Size(187, 32);
            button1.TabIndex = 5;
            button1.Text = "Check What to Bring";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(136, 260);
            label5.Name = "label5";
            label5.Size = new Size(0, 15);
            label5.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Sitka Text", 11.249999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 131);
            label4.Name = "label4";
            label4.Size = new Size(154, 21);
            label4.TabIndex = 9;
            label4.Text = "Tomorrow's Subject:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Sitka Text", 11.249999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(14, 165);
            label6.Name = "label6";
            label6.Size = new Size(122, 21);
            label6.TabIndex = 10;
            label6.Text = "Things to Bring:";
            // 
            // button2
            // 
            button2.Location = new Point(87, 338);
            button2.Name = "button2";
            button2.Size = new Size(92, 23);
            button2.TabIndex = 11;
            button2.Text = "Edit";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(185, 338);
            button3.Name = "button3";
            button3.Size = new Size(92, 23);
            button3.TabIndex = 12;
            button3.Text = "About";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(368, 428);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(listBox1);
            Controls.Add(Two);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private TextBox Two;
        private ListBox listBox1;
        private Button button1;
        private Label label5;
        private Label label4;
        private Label label6;
        private Button button2;
        private Button button3;
    }
}
