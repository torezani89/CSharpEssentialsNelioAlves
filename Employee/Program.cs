using Employee.Entities;
using System.Globalization;

CommonEmployee employy1 = new CommonEmployee("Bruno", 10, 50);
Console.WriteLine(employy1.Payment());

CommonEmployee outsourcedEmp = new OutsourcedEmployee("Rick", 12, 40, 100);
Console.WriteLine(outsourcedEmp.Payment());

List<CommonEmployee> employeeList = new List<CommonEmployee>();

Console.Write("Informe a quantidade de funcionários: ");
int n = int.Parse(Console.ReadLine());

for (int i = 0; i < n; i++)
{
    Console.WriteLine($"Dados do Empregado #{i+1}: ");
    Console.Write("É terceirizado? (s/n)");
    char ch = char.Parse(Console.ReadLine());
    Console.WriteLine("Digite o nome do funcionário: ");
    string name = Console.ReadLine();
    Console.WriteLine("Digite a quantidade de horas trabalhadas: ");
    int hours = int.Parse(Console.ReadLine());
    Console.WriteLine("Digite o valor da hora trabalhada: ");
    double valuePerHours = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
    if(ch == 's')
    {
        Console.WriteLine("Digite o valor da despesa adicional");
        double additionalCharge = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        employeeList.Add(new OutsourcedEmployee(name, hours, valuePerHours, additionalCharge));
    }
    else
    {
        employeeList.Add(new CommonEmployee(name, hours, valuePerHours));
    }
}

Console.WriteLine();
Console.WriteLine("Payments: ");
foreach (CommonEmployee emp in employeeList)
{
    Console.WriteLine($"{emp.name} - R${emp.Payment().ToString("F2", CultureInfo.InvariantCulture)}");
}

