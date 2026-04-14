using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task6
{
    public class BankAccount
    {
        public string accountNumber;
        public double balance = 0;

        public string Deposit(double amount)
        {
            balance += amount;
            return $"Внесено {amount}. Баланс: {balance}";
        }

        public string Withdraw(double amount)
        {
            if (amount > balance)
                return "Недостаточно средств";

            balance -= amount;
            return $"Снято {amount}. Баланс: {balance}";
        }
    }
}
