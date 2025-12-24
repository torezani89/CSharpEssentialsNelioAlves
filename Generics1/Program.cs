
using Generics1;

//PrintService<int> printService = new PrintService<int>();
PrintService<string> printService = new PrintService<string>();

Console.Write("How many values? ");
int n = int.Parse(Console.ReadLine());

for (int i = 0; i < n; i++)
{
    Console.WriteLine("Digite o valor da posição " +  i);
    //int x = int.Parse(Console.ReadLine());
    string x = Console.ReadLine();
    printService.AddValue(x);
}

printService.Print();
Console.WriteLine("First: " + printService.First());
