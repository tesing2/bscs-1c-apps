using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PACKPAL
{
    public partial class Form1 : Form
    {
        private Dictionary<string, List<string>> packData = new Dictionary<string, List<string>>();

        public Form1()
        {
            InitializeComponent();

            // ADD YOUR DEFAULT SUBJECTS INTO DICTIONARY
            packData["programming"] = new List<string> { "Laptop", "Charger", "Notebook" };
            packData["math"] = new List<string> { "Calculator", "Pen", "Notebook" };
            packData["science"] = new List<string> { "Lab Manual", "Pen", "Notebook" };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string subject = Two.Text.ToLower();
            listBox1.Items.Clear();

            if (packData.ContainsKey(subject))
            {
                foreach (string item in packData[subject])
                {
                    listBox1.Items.Add(item);
                }
            }
            else
            {
                listBox1.Items.Add("Subject Not Found");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(packData);
            form2.ShowDialog();
        }
        private void label1_paint(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void panel1_Paint(object sender, EventArgs e)
        {

        }
        private void panel2_Paint(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.ShowDialog();
        }
    }
}