using System;
using System.Collections.Generic;
using ConsoleApp11.Complexxx;

namespace Medvedev
{
    class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Complex a = new Complex(3, 4);
            Complex b = new Complex(1, -2);
            Complex c = new Complex(5);
            Complex d = new Complex(3, 4);
            Complex z = new Complex();

            Console.WriteLine("=== Исходные числа ===");
            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"c = {c}");
            Console.WriteLine($"d = {d}");
            Console.WriteLine($"z = {z}");

            Console.WriteLine("\n=== Арифметика ===");
            Console.WriteLine($"a + b = {a + b}");   // 4 + 2i
            Console.WriteLine($"a - b = {a - b}");   // 2 + 6i
            Console.WriteLine($"a * b = {a * b}");   // 11 - 2i

            Console.WriteLine("\n=== == и != ===");
            Console.WriteLine($"a == d:       {a == d}");       // True
            Console.WriteLine($"a == b:       {a == b}");       // False
            Console.WriteLine($"a != b:       {a != b}");       // True
            Console.WriteLine($"a == null:    {a == null}");    // False
            Console.WriteLine($"null == a:    {null == a}");    // False
            Console.WriteLine($"null == null: {null == null}"); // True

            Console.WriteLine("\n=== Equals и GetHashCode ===");
            Console.WriteLine($"a.Equals(d):                    {a.Equals(d)}");
            Console.WriteLine($"a.Equals(b):                    {a.Equals(b)}");
            Console.WriteLine($"a.Equals(null):                 {a.Equals(null)}");
            Console.WriteLine($"a.Equals(\"строка\"):              {a.Equals("строка")}");
            Console.WriteLine($"a.GetHashCode() == d.GetHashCode(): {a.GetHashCode() == d.GetHashCode()}");

            Console.WriteLine("\n=== Dictionary ===");
            var dict = new Dictionary<Complex, string>();
            dict[a] = "комплекс a";
            Console.WriteLine($"ContainsKey(d): {dict.ContainsKey(d)}");   // True
            Console.WriteLine($"ContainsKey(b): {dict.ContainsKey(b)}");   // False
        }
    }
}