using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cinok
{
    public partial class Arthur : Form
    {
        public Arthur()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void персонадиToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void restlerGablerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 juju = new Form7();
            juju.Show();
        }

        private void yujiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 yujiopen = new Form1();
            yujiopen.Show();
        }

        private void tenShadowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 Megu = new Form2();
            Megu.Show();

        }

        private void switcherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 Todo = new Form3();
            Todo.Show();
        }

        private void headOfTheHeiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 Naoya = new Form4();
            Naoya.Show();
        }

        private void aspiringMangakaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 pidor = new Form5();
            pidor.Show();
        }

        private void hiredKillerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 gamble = new Form6();
            gamble.Show();
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
