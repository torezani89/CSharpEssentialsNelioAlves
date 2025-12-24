using Heranca_Polimorfismo.Entities;
using System.Globalization;

//Account poup1 = new SavingsAccount(2001, "Alex", 500.0, 0.01);
//Account poup2 = new SavingsAccount(2002, "Anna", 500.0, 0.01);
//Account poup3 = new SavingsAccount(2003, "Bruno", 500.0, 0.01);

//Account account1 = new BusinessAccount(1001, "Maria Silva", 5000.00, 10000.00);
//Account account2 = new BusinessAccount(1002, "João Santos", 3000.00, 5000.00);
//Account account3 = new BusinessAccount(1003, "Ana Costa", 8000.00, 15000.00);

List<Account> lista = new List<Account>()
{
    new SavingsAccount(2001, "Alex", 500.0, 0.01),
    new SavingsAccount(2002, "Anna", 500.0, 0.01),
    new SavingsAccount(2003, "Bruno", 500.0, 0.01),
    new BusinessAccount(1001, "Maria Silva", 500.00, 10000.00),
    new BusinessAccount(1002, "João Santos", 500.00, 5000.00),
    new BusinessAccount(1003, "Ana Costa", 500.00, 15000.00)
};

foreach (Account conta in lista) // SavingsAccount e BusinessAccount tbm são objetos Account (herança)
{
    conta.Withdraw(10.0);
}

foreach (Account conta in lista)
{
    Console.WriteLine($"Conta: { conta.Number} - Saldo { conta.Balance.ToString("F2", CultureInfo.InvariantCulture)}");
}
//saída:
//Conta: 2001 - Saldo 483.00
//Conta: 2002 - Saldo 483.00
//Conta: 2003 - Saldo 483.00
//Conta: 1001 - Saldo 485.00
//Conta: 1002 - Saldo 485.00
//Conta: 1003 - Saldo 485.00


