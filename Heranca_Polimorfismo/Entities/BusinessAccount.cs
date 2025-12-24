namespace Heranca_Polimorfismo.Entities
{
    class BusinessAccount : Account
    {
        public double LoanLimit { get; set; } // limite de empréstimo

        public BusinessAccount () { }

        public BusinessAccount(int number, string holder, double balance, double loanLimit) 
            : base(number, holder, balance) // reuso do construtor do pai
        {
            LoanLimit = loanLimit;
        }

        public void Loan(double amount) // empréstimo
        {
            if(amount <= LoanLimit)
            {
                Balance += amount; // empréstimo é depositado no saldo da conta
            }
        }
    }
}
