
using arrays_lists;
using System.Globalization;

Console.WriteLine("Informe o número de produtos:");
int n = int.Parse(Console.ReadLine());

Product[] vect = new Product[n]; // arrays são declarados passando o nro de elementos

for (int i = 0; i < n; i++)
{
    Console.WriteLine($"Informe o nome do produto {i + 1}:");
    string nome = Console.ReadLine();
    Console.WriteLine($"Informe o preço do produto {i + 1}:");
    double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
    vect[i] = new Product(nome, preco);
}

double sum = 0.0;

for (int i = 0; i < n; i++)
{
    sum += vect[i].Preco;
}

double avg = sum / n;

Console.WriteLine($"Average Price: {avg.ToString("F2", CultureInfo.InvariantCulture)}");

//class Program
//{
//    static void Main(string[] args)
//    {


//    }
//}

