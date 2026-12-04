using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Podstanovka_babara_riskov.Knight;

namespace Podstanovka_babara_riskov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void ShowAttack(Fighter fighter)
        {
            int damage = fighter.attack();
            label1.Text = "Урон:" + damage;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ShowAttack(new Knight());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowAttack(new Archer());
        }
    }

}
