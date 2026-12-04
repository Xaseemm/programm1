using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Podstanovka_babara_riskov
{
    public abstract class Fighter
    {
        public abstract int attack();

    }
    public class Knight : Fighter
    {
        public override int attack()
        {
            return 20;
        }

        public class Archer : Fighter
        {
            public override int attack()
            {
                return 15;
            }
        }


    }
}