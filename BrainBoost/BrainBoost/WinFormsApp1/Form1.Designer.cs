namespace WinFormsApp1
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
            button32 = new Button();
            button5 = new Button();
            button4 = new Button();
            button2 = new Button();
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // button32
            // 
            button32.Location = new Point(119, 406);
            button32.Name = "button32";
            button32.Size = new Size(233, 69);
            button32.TabIndex = 7;
            button32.Text = "Quit";
            button32.UseVisualStyleBackColor = true;
            button32.Click += button32_Click;
            // 
            // button5
            // 
            button5.Location = new Point(119, 331);
            button5.Name = "button5";
            button5.Size = new Size(233, 69);
            button5.TabIndex = 6;
            button5.Text = "About";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click_1;
            // 
            // button4
            // 
            button4.Location = new Point(119, 181);
            button4.Name = "button4";
            button4.Size = new Size(233, 69);
            button4.TabIndex = 5;
            button4.Text = "Subjects";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click_1;
            // 
            // button2
            // 
            button2.Location = new Point(119, 256);
            button2.Name = "button2";
            button2.Size = new Size(233, 69);
            button2.TabIndex = 3;
            button2.Text = "Grade Calculator";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkSeaGreen;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(475, 140);
            panel1.TabIndex = 8;
            panel1.Paint += panel1_Paint_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(108, 44);
            label1.Name = "label1";
            label1.Size = new Size(237, 55);
            label1.TabIndex = 10;
            label1.Text = "INTELLIFY";
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkSeaGreen;
            panel2.Location = new Point(-2, 512);
            panel2.Name = "panel2";
            panel2.Size = new Size(480, 44);
            panel2.TabIndex = 9;
            panel2.Paint += panel2_Paint;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.Ivory;
            ClientSize = new Size(474, 555);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button32);
            Controls.Add(button5);
            Controls.Add(button2);
            Controls.Add(button4);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Ilocos Empanada";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button button4;
        private Button button2;
        private Button button32;
        private Button button5;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
    }
}
