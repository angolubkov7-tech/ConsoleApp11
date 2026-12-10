using System;
using System.Collections;

namespace Medvedev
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


    class Building
    {
        private int number; //уникальный номер
        private double height; //высота 
        private int floors; //этажность
        private int apartments; //количество кваритир
        private int entrances; //количество подьездов

        private static int lastNumber = 0;

        private static int GetNextNumber()
        {
            lastNumber++;
            return lastNumber;
        }

        internal Building()
        {
            number = GetNextNumber();
        }

        internal Building(double height, int floors) : this() 
        {
            SetHeight(height);
            SetFloors(floors);
        }

        internal Building(double height, int floors, int apartments, int entrances) : this()
        {
            SetHeight(height);
            SetFloors(floors);
            SetApartments(apartments);
            SetEntrances(entrances);
        }
        
        public void SetHeight(double height)
        {
            if (height > 0) { this.height = height; }
        }

        public void SetFloors(int floors)
        {
            if (floors > 0) { this.floors = floors; }
        }

        public void SetApartments(int apartments)
        {
            if (apartments > 0) { this.apartments = apartments; }
        }

        public void SetEntrances(int entrances)
        {
            if (entrances > 0) { this.entrances = entrances; }
        }

        //Методы присвоения
        public int GetNumber() { return number; }
        public double GetHeight() { return height; }
        public int GetFloors() { return floors; }
        public int GetApartments() { return apartments; }
        public int GetEntrances() { return entrances; }

        //Методы вычислений
        public double FloorHeight()
        {
            if (floors == 0) return 0;
            return height / floors;
        }

        //Вычисления квартир в одном подьезде
        public double ApartmentsPerEntrance()
        {
            if (entrances == 0) return 0;
            return apartments / entrances;
        }

        //Количество квартир на одном этаже
        public double ApartmentsPerFloor()
        {
            if (floors == 0) return 0;
            return (double)apartments / floors;
        }

        //Печать
        public void Print()
        {
            Console.WriteLine($"Номер здания: {number}");
            Console.WriteLine($"Высота: {height}");
            Console.WriteLine($"Этажность: {floors}");
            Console.WriteLine($"Квартир: {apartments}");
            Console.WriteLine($"Подьездов: {entrances}");
            Console.WriteLine($"Высота этажа: {FloorHeight():F3}");
            Console.WriteLine($"Количество квартир на одном этаже: {ApartmentsPerFloor():F1}");
            Console.WriteLine($"Количество кварир в подьезде: {ApartmentsPerEntrance():F1}");
        }
    }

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