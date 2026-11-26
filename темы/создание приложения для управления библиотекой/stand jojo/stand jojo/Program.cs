using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stand_jojo
{
    class Stand
    {
        int damage;
        string ability;
        int hp;
        string name;
        public void Timestop() {
            Console.WriteLine(" Time is stoped for 2 seconds");
        }
        public void Timeskip()
        {
            Console.WriteLine("time is skiped for 5 seconds");

        }
        }
        internal class Program
        {
            static void Main(string[] args)
            {
            Stand TheWorld=new Stand();
            Stand StarPlatinum=new Stand();
            TheWorld.Timestop();
            Console.ReadLine();
            }
        }
    
}