using System;
using System.Collections;
using System.IO;

namespace Medvedev
{
    enum AccountType
    {
        Deposit,
        Credit,
        Settlement,
        Savings
    }

    class BankAccount
    {
        private static int nextAccountNumber = 1;

        private int accountNumber;
        private decimal balance;
        private AccountType type;

        private static int GenerateAccountNumber()
        {
            int number = nextAccountNumber;
            nextAccountNumber++;
            return number;
        }

        internal BankAccount()
        {
            accountNumber = GenerateAccountNumber();
        }

        internal BankAccount(decimal balance) : this()
        {
            this.balance = balance;
        }

        internal BankAccount(AccountType type) : this()
        {
            this.type = type;
        }

        internal BankAccount(decimal balance, AccountType type) : this()
        {
            this.balance = balance;
            this.type = type;
        }

        public int AccountNumber
        {
            get { return accountNumber; }
        }

        public decimal Balance
        {
            get { return balance; }
        }

        public AccountType Type
        {
            get { return type; }
        }

        public void Access()
        {
            Console.Write("Введите баланс: ");
            decimal b;
            while (!decimal.TryParse(Console.ReadLine(), out b) || b < 0)
                Console.Write("Некорректно, повторите: ");

            balance = b;

            Console.WriteLine("Выберите тип счёта:");
            Console.WriteLine("1 — депозитный");
            Console.WriteLine("2 — кредитный");
            Console.WriteLine("3 — расчётный");
            Console.WriteLine("4 — сберегательный");
            Console.Write("Ваш выбор: ");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1) type = AccountType.Deposit;
            else if (choice == 2) type = AccountType.Credit;
            else if (choice == 3) type = AccountType.Settlement;
            else type = AccountType.Savings;

            Console.WriteLine("Выберите действие со счётом:");
            Console.WriteLine("1 - Снять деньги");
            Console.WriteLine("2 - Пополнить счёт");
            Console.Write("Ваш выбор: ");
            int action;
            while (!int.TryParse(Console.ReadLine(), out action) || action < 1 || action > 2)
                Console.Write("Некорректно (1–2), повторите: ");

            if (action == 1)
            {
                Console.Write("Какую сумму хотите снять: ");
                decimal db = decimal.Parse(Console.ReadLine());
                TakeOff(db);
            }
            else if (action == 2)
            {
                Console.Write("Какую сумму хотите положить: ");
                decimal bd = decimal.Parse(Console.ReadLine());
                Put(bd);
            }
        }

        private void TakeOff(decimal db)
        {
            if (db > balance)
                Console.WriteLine($"Недостаточно средств на счёте {Type}");
            else
                balance -= db;
        }

        private void Put(decimal bd)
        {
            balance += bd;
        }

        public void Conclusion()
        {
            Console.WriteLine($"Номер счёта: {accountNumber}");
            Console.WriteLine($"Баланс: {balance:F2} руб.");
            Console.WriteLine($"Тип: {TypeToRussian(type)}");
        }

        private static string TypeToRussian(AccountType t)
        {
            if (t == AccountType.Deposit) return "депозитный";
            if (t == AccountType.Credit) return "кредитный";
            if (t == AccountType.Settlement) return "расчётный";
            if (t == AccountType.Savings) return "сберегательный";
            return "неизвестный";
        }

        public override string ToString()
        {
            return $"Счёт № {accountNumber} | тип: {TypeToRussian(type)} | баланс: {balance:F2} руб.";
        }

        public void Transfer(BankAccount fromAccount, decimal amount)
        {
            fromAccount.balance -= amount;
            this.balance += amount;
        }
    }

    class BankAccountFactory
    {
        private Hashtable accounts = new Hashtable();

        public int CreateAccount()
        {
            BankAccount acc = new BankAccount();
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }

        public int CreateAccount(decimal balance)
        {
            BankAccount acc = new BankAccount(balance);
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }

        public int CreateAccount(AccountType type)
        {
            BankAccount acc = new BankAccount(type);
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }

        public int CreateAccount(decimal balance, AccountType type)
        {
            BankAccount acc = new BankAccount(balance, type);
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }

        public BankAccount GetAccount(int number)
        {
            return accounts[number] as BankAccount;
        }

        public bool CloseAccount(int number)
        {
            if (!accounts.ContainsKey(number))
                return false;

            accounts.Remove(number);
            return true;
        }

        public int Count
        {
            get { return accounts.Count; }
        }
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

            BankAccount closedAccount = factory.GetAccount(number3);
            Console.WriteLine(closedAccount == null
                ? $"Счёт №{number3} больше не существует."
                : $"Счёт №{number3} всё ещё доступен.");
        }
    }
}