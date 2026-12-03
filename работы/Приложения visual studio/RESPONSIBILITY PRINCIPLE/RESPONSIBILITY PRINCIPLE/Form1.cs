using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RESPONSIBILITY_PRINCIPLE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hero hero = new Hero();
            hero.name=  textBox1.Text;
            hero.level = 1;
            HeroFormatter formatter = new HeroFormatter();
            label1.Text = formatter.Getinfo(hero);

        }
    }
}
