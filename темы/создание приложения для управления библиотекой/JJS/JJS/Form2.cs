using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JJS
{
    public partial class Form2 : Form
    {
       
        public Form2(string password, string login)
        {
            InitializeComponent();
            txtlog.Text = "Login: " + login;
            txtpass.Text = "Password: " + password;
           password = password;
           login = login;
        }

        private void txtpass_Click(object sender, EventArgs e)
        {

        }
    }
}
