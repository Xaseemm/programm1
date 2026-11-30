using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static lb3alt.Form1;
using static lb3alt.Form1.Calculator;

namespace lb3alt
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class Calculator
        {
            public virtual double Calculate(double a, double b)
            {
                {
                    return a + b;
                }
            }
            public class SubstractCalculator : Calculator
            {
                public override double Calculate(double a, double b)
                {
                    return a - b;
                }
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Calculator calculator = new Calculator();
            CalculateAndShow(calculator, "результат сложения :");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Calculator calculator = new SubstractCalculator();
            CalculateAndShow(calculator, "результат сложения :");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            label1.Text = "";
            textBox1.Focus();
        }
        private void CalculateAndShow(Calculator calculator, string label1Text)
        {

            double num1;
            double num2;
            if (!double.TryParse(textBox1.Text, out num1) || !double.TryParse(textBox2.Text, out num2))
            {
                {
                    label1.Text = "Введите 2 числа";
                    return;
                }

            }

            double result = calculator.Calculate(num1, num2);
            label1.Text = label1Text + result;
        }


    }
}
