namespace Heranca_Polimorfismo.Entities
{
    class SavingsAccount : Account
    {
        public double InterestRate { get; set; }

        public SavingsAccount() { }

        public SavingsAccount(int number, string holder, double balance, double interestRate)
            : base(number, holder, balance)
        {
            InterestRate = interestRate;
        }

        public void UpdateBalance()
        {
            Balance += Balance * InterestRate;
        }

        public override void Withdraw(double amount) // sobrescreve método withdraw (virtual) da classe pai
        {
            base.Withdraw(amount); // { Balance += amount }
            Balance -= 2.0;
        }

    }
}
