using System;
using System.Collections.Generic;

namespace ConsoleApp11.Complexxx
{
    internal class Complex
    {
        private double real;
        private double imaginary;

        public Complex()
        {
            real = 0;
            imaginary = 0;
        }

        public Complex(double real)
        {
            this.real = real;
            this.imaginary = 0;
        }

        public Complex(double real, double imaginary)
        {
            this.real = real;
            this.imaginary = imaginary;
        }

        public double Real { get { return real; } }
        public double Imaginary { get { return imaginary; } }

        public static bool operator ==(Complex a, Complex b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;
            return a.real == b.real && a.imaginary == b.imaginary;
        }

        public static bool operator !=(Complex a, Complex b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            Complex other = obj as Complex;
            if (other == null) return false;
            return this == other;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + real.GetHashCode();
            hash = hash * 31 + imaginary.GetHashCode();
            return hash;
        }

        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(a.real + b.real, a.imaginary + b.imaginary);
        }

        public static Complex operator -(Complex a, Complex b)
        {
            return new Complex(a.real - b.real, a.imaginary - b.imaginary);
        }

        public static Complex operator *(Complex a, Complex b)
        {
            double r = a.real * b.real - a.imaginary * b.imaginary;
            double i = a.real * b.imaginary + a.imaginary * b.real;
            return new Complex(r, i);
        }

        public override string ToString()
        {
            bool realZero = real == 0;
            bool imagZero = imaginary == 0;

            if (realZero && imagZero) return "0";
            if (imagZero) return real.ToString("G");

            string im;
            if (imaginary == 1) im = "i";
            else if (imaginary == -1) im = "-i";
            else im = imaginary.ToString("G") + "i";

            if (realZero)
                return im;

            if (imaginary > 0)
                return real.ToString("G") + " + " + im;

            return real.ToString("G") + " - " + (imaginary == -1 ? "i" : Math.Abs(imaginary).ToString("G") + "i");
        }
    }
}
