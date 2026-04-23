using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _246Inkaps
{
    internal class BankAccount
    {
        public string Owner { get; set; }

        public double Balance { get; private set; }

        public void Deposit(double amount)
        {
            if (amount > 0)
                Balance += amount;
        }

        public string Show()
        {
            return Owner + ", баллансс " + Balance;
        }

    }
}
