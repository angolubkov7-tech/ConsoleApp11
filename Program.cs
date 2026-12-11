using System;
using System.Collections;
using ConsoleApp11.Classes;

namespace Medvedev
{
    class Program
    {
        public static void Main()
        {
            int n1 = Creator.CreateBuild();
            int n2 = Creator.CreateBuild(15, 5, 60, 2);
            int n3 = Creator.CreateBuild(30, 10, 120, 4);

            Building b3 = Creator.GetBuilding(n3);
            b3.SetHeight(45.5);
            b3.SetFloors(15);
            b3.SetApartments(180);
            b3.SetEntrances(3);

            Building b1 = Creator.GetBuilding(n1);
            Building b2 = Creator.GetBuilding(n2);

            b1.Print();
            Console.WriteLine();
            b2.Print();
            Console.WriteLine();
            b3.Print();
            Console.WriteLine();

            Console.WriteLine($"Всего зданий: {Creator.Count}");

            Console.WriteLine($"\nУдаляем здание с номером №2 {n2}");
            bool remove = Creator.RemoveBuilding(n2);
            Console.WriteLine(remove ? "Удаленно" : "Здание не найдено");

        }
    }
}