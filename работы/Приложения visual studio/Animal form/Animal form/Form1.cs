using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Animal_form
{
    public partial class Form1 : Form
    {
        private List<Animal> animals=new List<Animal>();  
        public Form1()
        {
            InitializeComponent();
            ComboBoxAnimalType.Items.Add("Dog");
            ComboBoxAnimalType.Items.Add("cat");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text;
            int age = (int)numericUpDownAge.Value;
            Animal animal = null;
            if (ComboBoxAnimalType.SelectedItem.ToString() == "Dog")
            {
                animal = new Dog { Name = name, Age = age };

            }
            else if (ComboBoxAnimalType.SelectedItem.ToString() == "Cat") ;
            {
                animal= new Cat { Name = name, Age = age };
            }
            if (animal != null)
            {
                animals.Add(animal);
                listBoxAnimals.Items.Add($"{animal.Name},{animal.Age},years old,says {animal.Speak()}");
            }

        }


        private void listBoxAnimals_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
