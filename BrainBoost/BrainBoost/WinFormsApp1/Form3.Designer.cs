namespace WinFormsApp1
{
    partial class Form3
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
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnGNED06 = new Button();
            btnGNED01 = new Button();
            btnFITT2 = new Button();
            btnGNED12 = new Button();
            btnGNED03 = new Button();
            button1 = new Button();
            panel2 = new Panel();
            label1 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnGNED06
            // 
            btnGNED06.Location = new Point(40, 167);
            btnGNED06.Name = "btnGNED06";
            btnGNED06.Size = new Size(190, 77);
            btnGNED06.TabIndex = 1;
            btnGNED06.Text = "GNED 06";
            btnGNED06.UseVisualStyleBackColor = true;
            btnGNED06.Click += btnGNED06_Click;
            // 
            // btnGNED01
            // 
            btnGNED01.Location = new Point(148, 333);
            btnGNED01.Name = "btnGNED01";
            btnGNED01.Size = new Size(190, 77);
            btnGNED01.TabIndex = 2;
            btnGNED01.Text = "GNED 01";
            btnGNED01.UseVisualStyleBackColor = true;
            btnGNED01.Click += btnGNED01_Click;
            // 
            // btnFITT2
            // 
            btnFITT2.Location = new Point(263, 167);
            btnFITT2.Name = "btnFITT2";
            btnFITT2.Size = new Size(190, 77);
            btnFITT2.TabIndex = 3;
            btnFITT2.Text = "FITT 2";
            btnFITT2.UseVisualStyleBackColor = true;
            btnFITT2.Click += btnFITT2_Click;
            // 
            // btnGNED12
            // 
            btnGNED12.Location = new Point(263, 250);
            btnGNED12.Name = "btnGNED12";
            btnGNED12.Size = new Size(190, 78);
            btnGNED12.TabIndex = 4;
            btnGNED12.Text = "GNED 12";
            btnGNED12.UseVisualStyleBackColor = true;
            btnGNED12.Click += btnGNED12_Click;
            // 
            // btnGNED03
            // 
            btnGNED03.Location = new Point(40, 250);
            btnGNED03.Name = "btnGNED03";
            btnGNED03.Size = new Size(190, 77);
            btnGNED03.TabIndex = 5;
            btnGNED03.Text = "GNED 03";
            btnGNED03.UseVisualStyleBackColor = true;
            btnGNED03.Click += btnGNED03_Click;
            // 
            // button1
            // 
            button1.Location = new Point(334, 443);
            button1.Name = "button1";
            button1.Size = new Size(119, 38);
            button1.TabIndex = 6;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkSeaGreen;
            panel2.Location = new Point(-95, 503);
            panel2.Name = "panel2";
            panel2.Size = new Size(666, 104);
            panel2.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(207, 85);
            label1.Name = "label1";
            label1.Size = new Size(237, 55);
            label1.TabIndex = 10;
            label1.Text = "INTELLIFY";
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkSeaGreen;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-95, -47);
            panel1.Name = "panel1";
            panel1.Size = new Size(581, 183);
            panel1.TabIndex = 12;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Ivory;
            ClientSize = new Size(484, 561);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(btnGNED03);
            Controls.Add(btnGNED12);
            Controls.Add(btnFITT2);
            Controls.Add(btnGNED01);
            Controls.Add(btnGNED06);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnGNED06;
        private Button btnGNED01;
        private Button btnFITT2;
        private Button btnGNED12;
        private Button btnGNED03;
        private Button button1;
        private Panel panel2;
        private Label label1;
        private Panel panel1;
    }
}