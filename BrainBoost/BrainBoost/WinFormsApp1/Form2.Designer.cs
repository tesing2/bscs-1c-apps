namespace WinFormsApp1
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblGrade;
        private TextBox txtGrade;
        private Button btnCalculate;
        private Label lblResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblGrade = new Label();
            txtGrade = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            button1 = new Button();
            panel2 = new Panel();
            panel1 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblGrade
            // 
            lblGrade.Location = new Point(15, 182);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(108, 36);
            lblGrade.TabIndex = 0;
            lblGrade.Text = "Enter Grade:";
            // 
            // txtGrade
            // 
            txtGrade.Location = new Point(129, 182);
            txtGrade.Name = "txtGrade";
            txtGrade.Size = new Size(321, 27);
            txtGrade.TabIndex = 1;
            txtGrade.TextChanged += txtGrade_TextChanged;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.White;
            btnCalculate.Location = new Point(285, 215);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(153, 33);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "Transmute";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.Location = new Point(43, 274);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(369, 41);
            lblResult.TabIndex = 3;
            lblResult.Text = "Transmuted Grade";
            // 
            // button1
            // 
            button1.Location = new Point(338, 447);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 4;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkSeaGreen;
            panel2.Location = new Point(0, 501);
            panel2.Name = "panel2";
            panel2.Size = new Size(479, 60);
            panel2.TabIndex = 11;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkSeaGreen;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-53, -56);
            panel1.Name = "panel1";
            panel1.Size = new Size(536, 195);
            panel1.TabIndex = 10;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(163, 95);
            label1.Name = "label1";
            label1.Size = new Size(237, 55);
            label1.TabIndex = 10;
            label1.Text = "INTELLIFY";
            label1.Click += label1_Click;
            // 
            // Form2
            // 
            BackColor = Color.Ivory;
            ClientSize = new Size(476, 559);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(lblGrade);
            Controls.Add(txtGrade);
            Controls.Add(btnCalculate);
            Controls.Add(lblResult);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form2";
            Text = "Grade Transmutation";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Button button1;
        private Panel panel2;
        private Panel panel1;
        private Label label1;
    }
}