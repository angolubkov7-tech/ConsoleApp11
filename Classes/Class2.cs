using Medvedev;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11.Classes
{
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
}
