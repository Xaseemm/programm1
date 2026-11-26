using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JJS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
 

        private void label4_Click(object sender, EventArgs e)
        {

            parolzab.Text= "poshel naxui";
            
         
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void voiti_Click(object sender, EventArgs e)
        {
            string login = txtlog.Text;
            string password = txtpass.Text;
            Form2 infoForm = new Form2(login, password);
            infoForm.Show();
        }

        private void txtpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            label5.Text = "А нахуй тебе новый аккаунт?";
        }
    }
    }
