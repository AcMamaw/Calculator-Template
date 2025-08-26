using System;
using System.Windows.Forms;

namespace Calculator_Template_Cadiente
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(Number1.Text);
                double num2 = Convert.ToDouble(Number2.Text);
                double result = num1 + num2;
                ResultTotal.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }

        private void Minus_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(Number1.Text);
                double num2 = Convert.ToDouble(Number2.Text);
                double result = num1 - num2;
                ResultTotal.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }

        private void Multiply_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(Number1.Text);
                double num2 = Convert.ToDouble(Number2.Text);
                double result = num1 * num2;
                ResultTotal.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }

        private void Divide_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(Number1.Text);
                double num2 = Convert.ToDouble(Number2.Text);

                if (num2 == 0)
                {
                    MessageBox.Show("Cannot divide by zero.");
                    return;
                }

                double result = num1 / num2;
                ResultTotal.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers.");
            }
        }
    }
}
