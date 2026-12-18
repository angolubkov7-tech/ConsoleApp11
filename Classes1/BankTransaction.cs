using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11.Classes1
{
    internal class BankTransaction
    {
        private readonly DateTime date;
        private readonly decimal amount;

        public BankTransaction(decimal amount)
        {
            this.amount = amount;
            this.date = DateTime.Now;
        }

        public DateTime Date { get { return date; } }
        public decimal Amount { get { return amount; } }

        public override string ToString()
        {
            return $"{date:dd.MM.yyyy HH:mm:ss} | {amount:+0.00;-0.00;0.00} руб.";
        }
    }
