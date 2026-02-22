using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // You can leave this empty for now
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }


        private void btnGNED06_Click(object sender, EventArgs e)
        {
            OpenQuiz("GNED06");
        }

        private void btnGNED01_Click(object sender, EventArgs e)
        {
            OpenQuiz("GNED01");
        }

        private void btnFITT2_Click(object sender, EventArgs e)
        {
            OpenQuiz("FITT2");
        }

        private void btnGNED12_Click(object sender, EventArgs e)
        {
            OpenQuiz("GNED12");
        }

        private void btnGNED03_Click(object sender, EventArgs e)
        {
            OpenQuiz("GNED03");
        }


        private void OpenQuiz(string subject)
        {
            // Open Form5 for the selected subject
            Form5 quizForm = new Form5(subject);
            quizForm.StartPosition = FormStartPosition.Manual;
            quizForm.Location = this.Location;

            this.Hide(); // hide Form3
            quizForm.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();          // hide Form4
            Application.OpenForms["Form1"].Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}