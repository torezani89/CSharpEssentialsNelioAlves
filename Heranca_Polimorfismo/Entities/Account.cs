namespace Heranca_Polimorfismo.Entities
{
    // se uma classe possuir ao menos um método abstrato, ela também deve ser abstrata
    // mas é possível uma classe ser abstrata e não possuir métodos abstratos
    abstract class Account
    {
        public int Number { get; private set; }
        public string Holder { get; private set; } // titular
        public double Balance { get; protected set; } // saldo

        public Account () { } // construtor padrão

        public Account(int number, string holder, double balance) // construtor de 3 args
        {
            Number = number;
            Holder = holder;
            Balance = balance;
        }

        // virtual: método é implementado, mas aceita sobrescrição
        // abstract: apenas assinatura -> implementação DEVE ser feita na classe filha
        public virtual void Withdraw(double amount)
        {
            Balance -= amount + 5.0; // valor sacado + taxa de saque
        }

        public void Deposit(double amount)
        {
            Balance += amount;
        }
    }
}
