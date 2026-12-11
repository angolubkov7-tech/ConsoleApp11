using Medvedev;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11.Classes1
{
    class BankAccountFactory
    {
        private static Hashtable accounts = new Hashtable();

        private BankAccountFactory() { }

        public static int CreateAccount()
        {
            BankAccount acc = new BankAccount();
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }

        public static int CreateAccount(decimal balance)
        {
            BankAccount acc = new BankAccount(balance);
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }

        public static int CreateAccount(AccountType type)
        {
            BankAccount acc = new BankAccount(type);
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }

        public static int CreateAccount(decimal balance, AccountType type)
        {
            BankAccount acc = new BankAccount(balance, type);
            accounts[acc.AccountNumber] = acc;
            return acc.AccountNumber;
        }

        public static BankAccount GetAccount(int number)
        {
            return accounts[number] as BankAccount;
        }

        public static bool CloseAccount(int number)
        {
            if (!accounts.ContainsKey(number)) return false;
            accounts.Remove(number);
            return true;
        }

        public static int Count
        {
            get { return accounts.Count; }
        }
    }
}
