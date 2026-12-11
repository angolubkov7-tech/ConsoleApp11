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

            BankAccountFactory factory = new BankAccountFactory();

            int number1 = factory.CreateAccount();
            int number2 = factory.CreateAccount(1000m, AccountType.Savings);
            int number3 = factory.CreateAccount(500m);

            Console.WriteLine($"Создано счетов: {factory.Count}");
            Console.WriteLine();

            Console.WriteLine("--- Счёт № 1 ---");
            BankAccount bank1 = factory.GetAccount(number1);
            bank1.Access();
            bank1.Conclusion();

            Console.WriteLine();
            Console.WriteLine("--- Счёт № 2 ---");
            BankAccount bank2 = factory.GetAccount(number2);
            bank2.Access();
            bank2.Conclusion();

            Console.WriteLine();
            Console.WriteLine("--- Счёт № 3 (без интерактива) ---");
            BankAccount bank3 = factory.GetAccount(number3);
            bank3.Conclusion();

            Console.WriteLine($"\nПеревод 100 руб. со счёта №{number1} на счёт №{number2}");
            try
            {
                bank2.Transfer(bank1, 100);
                bank1.Conclusion();
                bank2.Conclusion();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка перевода: {ex.Message}");
            }

            Console.WriteLine($"\nЗакрытие счёта №{number3}...");
            bool closed = factory.CloseAccount(number3);
            Console.WriteLine(closed ? "Счёт закрыт." : "Не удалось закрыть счёт.");
            Console.WriteLine($"Счетов осталось: {factory.Count}");

        }
    }
}