using System;
using System.Collections;
using System.IO;
using ConsoleApp11.Classes1;

namespace Medvedev
{
    enum AccountType
    {
        Deposit,
        Credit,
        Settlement,
        Savings
    }

    class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int n1 = BankAccountFactory.CreateAccount(1000m, AccountType.Savings);
            int n2 = BankAccountFactory.CreateAccount(1000m, AccountType.Savings);
            int n3 = BankAccountFactory.CreateAccount(500m, AccountType.Savings);
            int n4 = BankAccountFactory.CreateAccount(1000m, AccountType.Credit);

            BankAccount a = BankAccountFactory.GetAccount(n1);
            BankAccount b = BankAccountFactory.GetAccount(n2);
            BankAccount c = BankAccountFactory.GetAccount(n3);
            BankAccount d = BankAccountFactory.GetAccount(n4);

            Console.WriteLine("=== Информация о счетах ===");
            Console.WriteLine(a);
            Console.WriteLine(b);
            Console.WriteLine(c);
            Console.WriteLine(d);

            Console.WriteLine("\n=== Сравнение == на равенство (баланс + тип) ===");
            Console.WriteLine($"a == b (1000 Savings vs 1000 Savings): {a == b}");
            Console.WriteLine($"a == c (1000 Savings vs 500 Savings):  {a == c}");
            Console.WriteLine($"a == d (1000 Savings vs 1000 Credit):  {a == d}");
            Console.WriteLine($"a == a (тот же объект):                 {a == a}");

            Console.WriteLine("\n=== Сравнение != ===");
            Console.WriteLine($"a != b: {a != b}");
            Console.WriteLine($"a != c: {a != c}");

            Console.WriteLine("\n=== Сравнение с null ===");
            BankAccount nullAcc = null;
            Console.WriteLine($"a == null:       {a == nullAcc}");
            Console.WriteLine($"null == a:       {nullAcc == a}");
            Console.WriteLine($"null == null:    {nullAcc == null}");
            Console.WriteLine($"a != null:       {a != nullAcc}");

            Console.WriteLine("\n=== Equals ===");
            Console.WriteLine($"a.Equals(b):       {a.Equals(b)}");
            Console.WriteLine($"a.Equals(c):       {a.Equals(c)}");
            Console.WriteLine($"a.Equals(null):    {a.Equals(null)}");
            Console.WriteLine($"a.Equals(\"x\"):     {a.Equals("x")}");

            Console.WriteLine("\n=== GetHashCode ===");
            Console.WriteLine($"a.GetHashCode(): {a.GetHashCode()}");
            Console.WriteLine($"b.GetHashCode(): {b.GetHashCode()}");
            Console.WriteLine($"c.GetHashCode(): {c.GetHashCode()}");
            Console.WriteLine($"a и b равны → хеши совпадают:  {a.GetHashCode() == b.GetHashCode()}");
            Console.WriteLine($"a и c не равны → хеши различны: {a.GetHashCode() != c.GetHashCode()}");
        }
    }
}