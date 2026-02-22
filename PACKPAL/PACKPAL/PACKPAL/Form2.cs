using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PACKPAL
{
    public partial class Form2 : Form
    {
        private Dictionary<string, List<string>> packData;

        // Constructor that receives data from Form1
        public Form2(Dictionary<string, List<string>> data)
        {
            InitializeComponent();
            packData = data;
        }

        // ADD / UPDATE BUTTON
        private void button1_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim().ToLower();
            string item = txtItem.Text.Trim();

            if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(item))
            {
                MessageBox.Show("Please enter Subject and Item.");
                return;
            }

            if (!packData.ContainsKey(subject))
            {
                packData[subject] = new List<string>();
            }

            packData[subject].Add(item);

            MessageBox.Show("Item Added Successfully!");
            txtItem.Clear();
        }

        // SHOW ITEMS BUTTON
        private void button2_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim().ToLower();
            listBox2.Items.Clear();

            if (packData.ContainsKey(subject))
            {
                foreach (string item in packData[subject])
                {
                    listBox2.Items.Add(item);
                }
            }
            else
            {
                MessageBox.Show("No items found for this subject.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        // EDIT SELECTED ITEM
        private void btnEdit_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim().ToLower();

            if (listBox2.SelectedItem == null)
            {
                MessageBox.Show("Select an item to edit.");
                return;
            }

            if (!packData.ContainsKey(subject))
                return;

            int index = listBox2.SelectedIndex;
            packData[subject][index] = txtItem.Text;

            MessageBox.Show("Item Updated!");
            button2_Click(sender, e); // Refresh list
        }

        // DELETE SELECTED ITEM
        private void btnDelete_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim().ToLower();

            if (listBox2.SelectedItem == null)
            {
                MessageBox.Show("Select an item to delete.");
                return;
            }

            if (!packData.ContainsKey(subject))
                return;

            int index = listBox2.SelectedIndex;
            packData[subject].RemoveAt(index);

            MessageBox.Show("Item Deleted!");
            button2_Click(sender, e); // Refresh list
        }

        // WHEN CLICKING ITEM → LOAD INTO TEXTBOX (for editing)
        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem != null)
            {
                txtItem.Text = listBox2.SelectedItem.ToString();
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(subject))
            {
                MessageBox.Show("Enter a subject first.");
                return;
            }

            if (!packData.ContainsKey(subject))
            {
                MessageBox.Show("Subject not found.");
                return;
            }

            if (listBox2.SelectedItem == null)
            {
                MessageBox.Show("Select an item to delete.");
                return;
            }

            string selectedItem = listBox2.SelectedItem.ToString();

            packData[subject].Remove(selectedItem);

            MessageBox.Show("Item Deleted Successfully!");

            // Refresh list after delete
            listBox2.Items.Clear();
            foreach (string item in packData[subject])
            {
                listBox2.Items.Add(item);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Application.OpenForms["Form1"].Show();
        }
    }
}