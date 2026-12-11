using Medvedev;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11.Classes1
{


    internal class BankAccount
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

        public static bool operator ==(BankAccount a, BankAccount b)
        {
            if (ReferenceEquals(a, null) ||  ReferenceEquals(b, null)) return false;
            if (ReferenceEquals(a, null) &&  ReferenceEquals(b, null)) return true;

            return a.balance == b.balance && a.type == b.type;
        }

        public static bool operator !=(BankAccount a, BankAccount b) { return !(a == b); }

        public override bool Equals(object obj)
        {
            BankAccount other = obj as BankAccount;
            if (other == null) return false;
            return this == other;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + balance.GetHashCode();
            hash = hash * 31 + type.GetHashCode();
            return hash;
        }
    }
}   