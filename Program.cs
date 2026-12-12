using System;

namespace Medvedev
{
    class Fraction
    {
        private int numerator;
        private int denominator;

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть нулём");

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            int gcd = GCD(Math.Abs(numerator), denominator);
            this.numerator = numerator / gcd;
            this.denominator = denominator / gcd;
        }

        public Fraction(int numerator) : this(numerator, 1) { }
        public Fraction() : this(0, 1) { }

        public int Numerator { get { return numerator; } }
        public int Denominator { get { return denominator; } }

        private static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int t = b;
                b = a % b;
                a = t;
            }
            return a == 0 ? 1 : a;
        }

        public override string ToString()
        {
            if (denominator == 1) return numerator.ToString();
            return $"{numerator}/{denominator}";
        }

        public static bool operator ==(Fraction a, Fraction b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.numerator == b.numerator && a.denominator == b.denominator;
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            Fraction other = obj as Fraction;
            if (other == null) return false;
            return this == other;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + numerator.GetHashCode();
            hash = hash * 31 + denominator.GetHashCode();
            return hash;
        }

        public static bool operator <(Fraction a, Fraction b)
        {
            return a.numerator * b.denominator < b.numerator * a.denominator;
        }

        public static bool operator >(Fraction a, Fraction b)
        {
            return a.numerator * b.denominator > b.numerator * a.denominator;
        }

        public static bool operator <=(Fraction a, Fraction b)
        {
            return a.numerator * b.denominator <= b.numerator * a.denominator;
        }

        public static bool operator >=(Fraction a, Fraction b)
        {
            return a.numerator * b.denominator >= b.numerator * a.denominator;
        }

        public static Fraction operator +(Fraction a, Fraction b)
        {
            return new Fraction(
                a.numerator * b.denominator + b.numerator * a.denominator,
                a.denominator * b.denominator);
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            return new Fraction(
                a.numerator * b.denominator - b.numerator * a.denominator,
                a.denominator * b.denominator);
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(
                a.numerator * b.numerator,
                a.denominator * b.denominator);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на ноль");
            return new Fraction(
                a.numerator * b.denominator,
                a.denominator * b.numerator);
        }

        public static Fraction operator %(Fraction a, Fraction b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Деление на ноль");
            Fraction quotient = a / b;
            int intPart = (int)quotient;
            return a - b * intPart;
        }

        public static Fraction operator ++(Fraction a)
        {
            return new Fraction(a.numerator + a.denominator, a.denominator);
        }

        public static Fraction operator --(Fraction a)
        {
            return new Fraction(a.numerator - a.denominator, a.denominator);
        }

        public static implicit operator Fraction(int x)
        {
            return new Fraction(x, 1);
        }

        public static explicit operator int(Fraction f)
        {
            return f.numerator / f.denominator;
        }

        public static implicit operator float(Fraction f)
        {
            return (float)f.numerator / f.denominator;
        }

        public static explicit operator Fraction(float f)
        {
            if (f == 0) return new Fraction(0, 1);

            int sign = Math.Sign(f);
            f = Math.Abs(f);

            int wholePart = (int)f;
            float fractionPart = f - wholePart;

            const int precision = 1000000;
            int num = wholePart * precision + (int)Math.Round(fractionPart * precision);

            return new Fraction(sign * num, precision);
        }
    }

    class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Fraction a = new Fraction(1, 2);
            Fraction b = new Fraction(1, 3);
            Fraction c = new Fraction(2, 4);

            Console.WriteLine("=== Дроби ===");
            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");
            Console.WriteLine($"c = {c}  (2/4 сокращено до 1/2)");

            Console.WriteLine("\n=== == и != ===");
            Console.WriteLine($"a == c: {a == c}");
            Console.WriteLine($"a == b: {a == b}");
            Console.WriteLine($"a != b: {a != b}");
            Console.WriteLine($"a.Equals(c): {a.Equals(c)}");
            Console.WriteLine($"a.GetHashCode() == c.GetHashCode(): {a.GetHashCode() == c.GetHashCode()}");

            Console.WriteLine("\n=== Сравнения ===");
            Console.WriteLine($"a < b:  {a < b}");
            Console.WriteLine($"a > b:  {a > b}");
            Console.WriteLine($"a <= c: {a <= c}");
            Console.WriteLine($"a >= c: {a >= c}");

            Console.WriteLine("\n=== Арифметика ===");
            Console.WriteLine($"a + b = {a + b}");
            Console.WriteLine($"a - b = {a - b}");
            Console.WriteLine($"a * b = {a * b}");
            Console.WriteLine($"a / b = {a / b}");

            Fraction big = new Fraction(7, 2);
            Fraction small = new Fraction(1, 3);
            Console.WriteLine($"\nbig = {big}, small = {small}");
            Console.WriteLine($"big % small = {big % small}");

            Console.WriteLine("\n=== ++ и -- ===");
            Fraction d = new Fraction(3, 4);
            Console.WriteLine($"d = {d}");
            Console.WriteLine($"++d = {++d}");
            Console.WriteLine($"--d = {--d}");

            Console.WriteLine("\n=== Преобразования типов ===");
            Fraction f1 = 5;
            Console.WriteLine($"Fraction f1 = 5 → {f1}");

            int i = (int)new Fraction(7, 2);
            Console.WriteLine($"(int)(7/2) = {i}");

            float fl = new Fraction(1, 3);
            Console.WriteLine($"(float)(1/3) = {fl}");

            Fraction fromFloat = (Fraction)0.75f;
            Console.WriteLine($"(Fraction)0.75f = {fromFloat}");

            Console.WriteLine("\n=== Смешанные операции ===");
            Console.WriteLine($"a + 1 = {a + 1}");
            Console.WriteLine($"2 * a = {2 * a}");
            Console.WriteLine($"1 / a = {1 / a}");
        }
    }
}