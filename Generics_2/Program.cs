
using Generics_2.Entities;
using Generics_2.Services;

List<Product> list = new List<Product>();

Console.Write("Digite o número de elementos da lista: ");
int n = int.Parse(Console.ReadLine());

Console.WriteLine("Digite os de elementos da lista (nome, valor): ");

for (int i = 0; i < n; i++)
{
    string[] vect = Console.ReadLine().Split(',');
    Product product = new Product( vect[0], int.Parse(vect[1]) );
    list.Add(product);
}

CalculationService calculationService = new CalculationService();

Product max = calculationService.Max(list);

Console.WriteLine("Max: " + max);
