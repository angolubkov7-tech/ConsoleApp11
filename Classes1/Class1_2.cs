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
}
