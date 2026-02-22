namespace WinFormsApp1
{
    partial class Form5
    {
        private System.ComponentModel.IContainer components = null;
        private Label labelQuestion;
        private Button btnA;
        private Button btnB;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelQuestion = new Label();
            btnA = new Button();
            btnB = new Button();
            button1 = new Button();
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            btnD = new Button();
            btnC = new Button();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // labelQuestion
            // 
            labelQuestion.AutoSize = true;
            labelQuestion.Font = new Font("Segoe UI", 16F);
            labelQuestion.Location = new Point(27, 39);
            labelQuestion.Name = "labelQuestion";
            labelQuestion.Size = new Size(124, 37);
            labelQuestion.TabIndex = 0;
            labelQuestion.Text = "Question";
            labelQuestion.Click += labelQuestion_Click;
            // 
            // btnA
            // 
            btnA.BackColor = Color.White;
            btnA.Location = new Point(24, 313);
            btnA.Name = "btnA";
            btnA.Size = new Size(216, 41);
            btnA.TabIndex = 1;
            btnA.Text = "A";
            btnA.UseVisualStyleBackColor = false;
            // 
            // btnB
            // 
            btnB.BackColor = Color.White;
            btnB.Location = new Point(24, 373);
            btnB.Name = "btnB";
            btnB.Size = new Size(216, 41);
            btnB.TabIndex = 2;
            btnB.Text = "B";
            btnB.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.Location = new Point(338, 455);
            button1.Name = "button1";
            button1.Size = new Size(122, 39);
            button1.TabIndex = 5;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(labelQuestion);
            panel1.Location = new Point(34, 159);
            panel1.Name = "panel1";
            panel1.Size = new Size(422, 125);
            panel1.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(207, 88);
            label1.Name = "label1";
            label1.Size = new Size(237, 55);
            label1.TabIndex = 10;
            label1.Text = "INTELLIFY";
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkSeaGreen;
            panel2.Location = new Point(-96, 513);
            panel2.Name = "panel2";
            panel2.Size = new Size(666, 94);
            panel2.TabIndex = 15;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkSeaGreen;
            panel3.Controls.Add(label1);
            panel3.Location = new Point(-96, -47);
            panel3.Name = "panel3";
            panel3.Size = new Size(581, 183);
            panel3.TabIndex = 14;
            // 
            // btnD
            // 
            btnD.BackColor = Color.White;
            btnD.Location = new Point(246, 373);
            btnD.Name = "btnD";
            btnD.Size = new Size(216, 41);
            btnD.TabIndex = 4;
            btnD.Text = "D";
            btnD.UseVisualStyleBackColor = false;
            // 
            // btnC
            // 
            btnC.BackColor = Color.White;
            btnC.Location = new Point(246, 313);
            btnC.Name = "btnC";
            btnC.Size = new Size(216, 41);
            btnC.TabIndex = 3;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = false;
            btnC.Click += btnC_Click;
            // 
            // Form5
            // 
            BackColor = Color.Ivory;
            ClientSize = new Size(482, 561);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(btnA);
            Controls.Add(btnB);
            Controls.Add(btnC);
            Controls.Add(btnD);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form5";
            Text = "Quiz";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        private Button button1;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Panel panel3;
        private Button btnD;
        private Button btnC;
    }
}