// See https://aka.ms/new-console-template for more information

using System.Xml.Linq;

List<string> list = new List<string>();

list.Add("Maria");
list.Add("Alex");
list.Add("Bob");
list.Add("Marcos");
list.Add("Ana");
list.Add("Carol");
list.Add("Bruno");
list.Add("Rafael");

Console.WriteLine($"Iteração com for - quantidade de elementos: {list.Count}");
for (int i = 0; i < list.Count; i++)
{
    var elemento = list[i];
    Console.WriteLine(elemento.ToString());
}
Console.WriteLine("---------------------------");

Console.WriteLine("Insert: Inserir 'Vittorio' na terceira posição:");
//string nome = Console.ReadLine();
list.Insert(3, "Vittorio");
Console.WriteLine("---------------------------");

Console.WriteLine($"Iteração com foreach - quantidade de elementos: {list.Count}");
foreach (string obj in list)
{
    Console.WriteLine(obj);
}
Console.WriteLine("---------------------------");

Console.WriteLine("Função Find: buscar o primeiro nome que comece com a letra A:");
string s1 = list.Find(x => x[0] == 'A');
Console.WriteLine($"O primeiro nome encontrado com a letra A foi: {s1}"); // Alex
Console.WriteLine("---------------------------");

Console.WriteLine("Função FindLast: buscar o último nome que comece com a letra A:");
string s2 = list.FindLast(x => x[0] == 'A');
Console.WriteLine($"O último nome encontrado com a letra A foi: {s2}"); // Ana
Console.WriteLine("---------------------------");

Console.WriteLine($"FindAll: Filtrar nomes que contenham 5 caracteres:");
List<string> list2 = list.FindAll(x => x.Length == 5);
foreach(string obj in list2) Console.WriteLine(obj);
Console.WriteLine("---------------------------");

Console.WriteLine($"Remove: remover 'Alex' da lista:");
list.Remove("Alex"); // se não encontraro elemento, simplesmente não remove nada.
foreach (string obj in list) Console.WriteLine(obj);
Console.WriteLine("---------------------------");

Console.WriteLine($"RemoveAll: remover todo elemento que comece com a letra 'M':");
list.RemoveAll(x => x[0] == 'M');
foreach (string obj in list) Console.WriteLine(obj);
Console.WriteLine("---------------------------");

Console.WriteLine($"RemoveAt: remover o elemento da posição 0");
list.RemoveAt(0);
foreach (string obj in list) Console.WriteLine(obj);
Console.WriteLine("---------------------------");

Console.WriteLine($"RemoveRange: remover o intervalo de índices 1 a 3");
list.RemoveRange(1, 3);
foreach (string obj in list) Console.WriteLine(obj);









