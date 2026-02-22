using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form5 : Form
    {
        string subject;
        string correctAnswer;

        public Form5(string chosenSubject)
        {
            InitializeComponent();
            subject = chosenSubject;

            // Wire all buttons to the same event
            btnA.Click += Answer_Click;
            btnB.Click += Answer_Click;
            btnC.Click += Answer_Click;
            btnD.Click += Answer_Click;

            LoadQuestion();
        }

        void LoadQuestion()
        {
            if (subject == "DCIT23")
            {
                labelQuestion.Text = "What does CPU stand for?";
                btnA.Text = "Central Process Unit";
                btnB.Text = "Central Processing Unit";
                btnC.Text = "Computer Personal Unit";
                btnD.Text = "Control Processing Unit";
                correctAnswer = btnB.Text;
            }
            else if (subject == "GNED06")
            {
                labelQuestion.Text = "What is communication?";
                btnA.Text = "Sending and receiving information";
                btnB.Text = "Sleeping";
                btnC.Text = "Running";
                btnD.Text = "Eating";
                correctAnswer = btnA.Text;
            }
            else if (subject == "GNED01")
            {
                labelQuestion.Text = "What is citizenship?";
                btnA.Text = "Being part of a country";
                btnB.Text = "Owning land";
                btnC.Text = "Voting only";
                btnD.Text = "Traveling abroad";
                correctAnswer = btnA.Text;
            }
            else if (subject == "FITT2")
            {
                labelQuestion.Text = "What does BMI measure?";
                btnA.Text = "Height only";
                btnB.Text = "Weight only";
                btnC.Text = "Body mass based on height and weight";
                btnD.Text = "Muscle only";
                correctAnswer = btnC.Text;
            }
            else if (subject == "GNED12")
            {
                labelQuestion.Text = "Which is a basic human right?";
                btnA.Text = "Freedom of speech";
                btnB.Text = "Paying taxes";
                btnC.Text = "Going to work";
                btnD.Text = "Owning property";
                correctAnswer = btnA.Text;
            }
            else if (subject == "GNED03")
            {
                labelQuestion.Text = "Which of these is teamwork?";
                btnA.Text = "Working together to finish a task";
                btnB.Text = "Working alone";
                btnC.Text = "Playing video games";
                btnD.Text = "Sleeping";
                correctAnswer = btnA.Text;
            }
        }

        private void Answer_Click(object sender, EventArgs e)
        {
            Button clicked = (Button)sender;

            if (clicked.Text == correctAnswer)
                MessageBox.Show("Correct!");
            else
                MessageBox.Show("Wrong!");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();          // hide Form4
            Application.OpenForms["Form3"].Show();
        }

        private void labelQuestion_Click(object sender, EventArgs e)
        {

        }

        private void btnC_Click(object sender, EventArgs e)
        {

        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}