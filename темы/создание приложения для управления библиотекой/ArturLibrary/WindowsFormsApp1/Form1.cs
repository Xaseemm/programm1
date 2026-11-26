using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    
    public partial class Form1 : Form
    
  {
        private List<IBook> books = new List<IBook>();
        
        public Form1()
        {
            InitializeComponent();
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            var book = new Book
            {
                Title = txtBookTittle.Text,
                Author = txtAuthor.Text,
                txtISBN = txtISBN.Text
            };
        private void UpdateBookList()
        {
            lstBooks.Items.Clear();
            foreach (var book in books)
            {
                lstBooks.Items0.Add(book.Tittle);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if(lstBooks.SelectedItem!=null)
            {
                books.RemoveAt(lstBooks.SelectedItemsIndex);
                UpdateBookList(); 
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
