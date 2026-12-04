using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Razdelenie_interfeicov
{
    public interface IAttacker
    {
        string Attack();
    }
    public interface IHealer
    { 
    string Heal();
    }
    public class Warrior : IAttacker
    {
        public string Attack()
        {
            return "Воин атаковал мечом";

        }

    }
    public class Healer : IHealer
    {
        public string Heal()
        {
            return "Лекарь востановил здоровье";
        }
    }
}
