using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double grade = double.Parse(txtGrade.Text); // input: raw grade
                string transmuted;

                if (grade >= 97) transmuted = "1.0";
                else if (grade >= 94) transmuted = "1.25";
                else if (grade >= 91) transmuted = "1.5";
                else if (grade >= 88) transmuted = "1.75";
                else if (grade >= 85) transmuted = "2.0";
                else if (grade >= 82) transmuted = "2.25";
                else if (grade >= 79) transmuted = "2.5";
                else if (grade >= 76) transmuted = "2.75";
                else if (grade >= 75) transmuted = "3.0";
                else transmuted = "5.0";

                lblResult.Text = $"Transmuted Grade: {transmuted}";
            }
            catch
            {
                MessageBox.Show("Please enter a valid numeric grade.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();          // hide Form4
            Application.OpenForms["Form1"].Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtGrade_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}