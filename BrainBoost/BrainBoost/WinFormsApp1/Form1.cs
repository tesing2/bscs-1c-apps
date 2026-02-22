namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();

            // Set Form2 position same as Form1
            form3.StartPosition = FormStartPosition.Manual;
            form3.Location = this.Location;

            // Hide Form1
            this.Hide();

            // Show Form2
            form3.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();

            // Set Form2 position same as Form1
            form2.StartPosition = FormStartPosition.Manual;
            form2.Location = this.Location;

            // Hide Form1
            this.Hide();

            // Show Form2
            form2.Show();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();

            // Set Form2 position same as Form1
            form4.StartPosition = FormStartPosition.Manual;
            form4.Location = this.Location;

            // Hide Form1
            this.Hide();

            // Show Form2
            form4.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button32_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


