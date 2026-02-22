namespace PACKPAL
{
    partial class Form2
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
            panel2 = new Panel();
            label3 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtSubject = new TextBox();
            label1 = new Label();
            txtItem = new TextBox();
            listBox2 = new ListBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label2 = new Label();
            button4 = new Button();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.InactiveCaption;
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label5);
            panel2.Location = new Point(-7, -3);
            panel2.Name = "panel2";
            panel2.Size = new Size(375, 100);
            panel2.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Sitka Small", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(86, 65);
            label3.Name = "label3";
            label3.Size = new Size(189, 19);
            label3.TabIndex = 4;
            label3.Text = "Never forget what to bring!";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Stencil", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkSlateGray;
            label5.Location = new Point(66, 16);
            label5.Name = "label5";
            label5.Size = new Size(243, 57);
            label5.TabIndex = 3;
            label5.Text = "PackPal";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Sitka Text", 11.249999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 124);
            label4.Name = "label4";
            label4.Size = new Size(67, 21);
            label4.TabIndex = 11;
            label4.Text = "Subject:";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(88, 124);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(262, 23);
            txtSubject.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sitka Text", 11.249999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 160);
            label1.Name = "label1";
            label1.Size = new Size(48, 21);
            label1.TabIndex = 13;
            label1.Text = "Item:";
            label1.Click += label1_Click;
            // 
            // txtItem
            // 
            txtItem.Location = new Point(88, 160);
            txtItem.Name = "txtItem";
            txtItem.Size = new Size(262, 23);
            txtItem.TabIndex = 12;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.Location = new Point(12, 257);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(338, 109);
            listBox2.TabIndex = 14;
            // 
            // button1
            // 
            button1.Location = new Point(12, 207);
            button1.Name = "button1";
            button1.Size = new Size(166, 32);
            button1.TabIndex = 15;
            button1.Text = "Add/Update Data";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(184, 207);
            button2.Name = "button2";
            button2.Size = new Size(166, 32);
            button2.TabIndex = 16;
            button2.Text = "Show Pack List";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(253, 382);
            button3.Name = "button3";
            button3.Size = new Size(97, 32);
            button3.TabIndex = 17;
            button3.Text = "Back";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Sitka Small", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(88, 204);
            label2.Name = "label2";
            label2.Size = new Size(0, 19);
            label2.TabIndex = 18;
            // 
            // button4
            // 
            button4.Location = new Point(12, 382);
            button4.Name = "button4";
            button4.Size = new Size(97, 32);
            button4.TabIndex = 19;
            button4.Text = "Delete";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 426);
            Controls.Add(button4);
            Controls.Add(label2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(listBox2);
            Controls.Add(label1);
            Controls.Add(txtItem);
            Controls.Add(label4);
            Controls.Add(txtSubject);
            Controls.Add(panel2);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel2;
        private Label label4;
        private TextBox txtSubject;
        private Label label1;
        private TextBox txtItem;
        private ListBox listBox2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label2;
        private Label label3;
        private Label label5;
        private Button button4;
    }
}