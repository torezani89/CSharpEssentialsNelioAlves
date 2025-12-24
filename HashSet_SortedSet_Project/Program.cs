
using System.Collections;

HashSet<string> set = new HashSet<string>();

set.Add("notebook");
set.Add("tablet");
set.Add("iphone");

Console.WriteLine(set.Contains("notebook"));
Console.WriteLine(set.Contains("radio"));

Console.WriteLine("Elementos do conjunto:");
foreach (string elem in set)
{
    Console.WriteLine(elem);
}

SortedSet<int> a = new SortedSet<int>() { 2, 0, 10, 5, 4, 8, 6 };
SortedSet<int> b = new SortedSet<int>() { 7, 9, 5, 8, 6 };
//a.Add(1);
//a.Add(2);
//a.Add(3);
Console.Write("SortedSet a: ");
PrintCollection(a);
Console.Write("SortedSet b: ");
PrintCollection(b);

// union
SortedSet<int> c = new SortedSet<int>(a);
c.UnionWith(b);// insere em c todos os elementos de b, desde que ñ existam
Console.Write("a.UnionWith(b): ");
PrintCollection(c);

// intersection
SortedSet<int> d = new SortedSet<int>(a);
d.IntersectWith(b);
Console.Write("a.IntersectWith(b): ");
PrintCollection(d);

// difference
SortedSet<int> e = new SortedSet<int>(a);
e.ExceptWith(b);
Console.Write("a.ExceptWith(b): ");
PrintCollection(e);

static void PrintCollection<G> (IEnumerable<G> collection)
{
    foreach (G obj in collection)
    {
        Console.Write(obj + " ");
    }
    Console.WriteLine();
}



