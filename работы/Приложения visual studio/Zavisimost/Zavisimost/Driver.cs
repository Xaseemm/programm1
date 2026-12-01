using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zavisimost
{
    public class Driver
    {
        public void Drive(Car Car)
        {
            MessageBox.Show("Driving a " + Car.Model);
        }
    
    }

    
}
