using System;

namespace Assignment1.Models
{
    internal class BankAccount
    {
        private decimal _balance;

        public BankAccount(string owner, decimal balance)
        {
            Owner = owner;
            _balance = balance;
        }
        public decimal Balance => _balance;
        public string Owner { get; set; }
        
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be positive.");
            }
            _balance += amount;
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be positive.");
            }
            if (amount > _balance)
            {
                throw new InvalidOperationException("Insufficient funds for this withdrawal.");
            }
            _balance -= amount;
        }

        public virtual string GetAccountType()
        {
            return "Standard";
        }

        }
}
