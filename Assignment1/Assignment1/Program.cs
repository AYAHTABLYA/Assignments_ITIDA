using Assignment1.Models;
using System;

namespace Assignment1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount("Aya", 1000);

            account.Deposit(500);
            account.Withdraw(200);

            SavingsAccount savings = new SavingsAccount("Aya", 2000, 0.10m);
            savings.ApplyInterest();

            PremiumSavingsAccount premiumSavings = new PremiumSavingsAccount("Aya", 2000, 0.10m);
            premiumSavings.ApplyInterest();

                
            BankAccount[] accounts = new BankAccount[]
            {
                account,
                savings,
                premiumSavings
            };


            foreach (BankAccount acc in accounts)
            {
                Console.WriteLine($"Account Type: {acc.GetAccountType()}, Balance: {acc.Balance}");
            }

        }
    }
}
