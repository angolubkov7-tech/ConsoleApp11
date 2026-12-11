using Medvedev;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ConsoleApp11.Classes
{
    class Creator
    {
        private static Hashtable buildings = new Hashtable();

        private Creator() { }

        public static int CreateBuild()
        {
            Building b = new Building();
            buildings[b.GetNumber()] = b;
            return b.GetNumber();
        }

        public static int CreateBuild(double height, int floors)
        {
            Building b = new Building(height, floors);
            buildings[b.GetNumber()] = b;
            return b.GetNumber();
        }

        public static int CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building b = new Building(height, floors, apartments, entrances);
            buildings[b.GetNumber()] = b;
            return b.GetNumber();
        }

        public static Building GetBuilding(int number)
        {
            return buildings[number] as Building;
        }
        public static bool RemoveBuilding(int number)
        {
            if (!buildings.ContainsKey(number))
                return false;

            buildings.Remove(number);
            return true;
        }

        public static int Count
        {
            get { return buildings.Count; }
        }

    }
}
