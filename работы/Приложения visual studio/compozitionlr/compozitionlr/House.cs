using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace compozitionlr
{
    public class House
    {
        private Room livingRoom;
        private Room bedroom;
        public House()
        {
            livingRoom = new Room { Name = "livingroom" };
            bedroom = new Room { Name = "Bedroom" };


        }
        public string GetRoomsInfo()
        {
            return livingRoom.Name + "," + bedroom.Name;
        }

    }
    }

