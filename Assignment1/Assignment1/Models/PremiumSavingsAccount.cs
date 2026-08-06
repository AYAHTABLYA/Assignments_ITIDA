namespace Assignment1.Models
{
    internal class PremiumSavingsAccount : SavingsAccount
    {
        public PremiumSavingsAccount(string owner, decimal balance, decimal interestRate)
            : base(owner, balance, interestRate)
        {
        }

        public override string GetAccountType()
        {
            return "Premium Savings";

        }
        public new void ApplyInterest()
        {
            decimal interest = Balance * InterestRate * 2; 
            Deposit(interest);
        }

    }
}
