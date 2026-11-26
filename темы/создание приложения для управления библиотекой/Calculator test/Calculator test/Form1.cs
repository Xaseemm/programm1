using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator_test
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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void plus_Click(object sender, EventArgs e)
        {
            double  num1 = Convert.ToDouble(chislo1.Text);
            double num2 = Convert.ToDouble(chislo2.Text);
            znak.Text = "+";
            double result=num1 + num2;
            resultlbl.Text=result.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(chislo1.Text);
            double num2 = Convert.ToDouble(chislo2.Text);
            double result = num1 - num2;
            resultlbl.Text = result.ToString();
            znak.Text = "-";
        }

        private void umnoj_Click(object sender, EventArgs e)
        {

            double num1 = Convert.ToDouble(chislo1.Text);
            double num2 = Convert.ToDouble(chislo2.Text);
            double result = num1 * num2;
            znak.Text = "*";
            resultlbl.Text = result.ToString();
        }

        private void delit_Click(object sender, EventArgs e)
        {

            double num1 = Convert.ToDouble(chislo1.Text);
            double num2 = Convert.ToDouble(chislo2.Text);
            if (num2 != 0)
            {
                znak.Text = "/";
                double result = num1 / num2;
                resultlbl.Text = result.ToString();
            }
            else
            {
                MessageBox.Show("На ноль нельзя делить");
            }
        }

        private void clear_Click(object sender, EventArgs e)
        {
            chislo1.Clear();
            chislo2.Clear();
            resultlbl.Text = "";
        }

        private void chislo1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}
