using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RESPONSIBILITY_PRINCIPLE
{
    public class Hero
    {
        public string name;
        public int level;

    }
    public class HeroFormatter
    {
        public string Getinfo(Hero hero)
        {
            return "персонаж:" + hero.name + ",     Уровень:" + hero.level;
        }
    }
}