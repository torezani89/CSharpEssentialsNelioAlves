
using HashSet_Log_Usuarios.Entities;

HashSet<LogRecord> set = new HashSet<LogRecord>();
// Consjuntos (Sets) não aceitam elementos repetidos


//Console.Write("Enter file full path: ");
//string path = Console.ReadLine();
string path = @"C:\Users\Bruno\AppData\Local\Temp\log-usuarios.txt";

try
{
    using (StreamReader sr = File.OpenText(path))
    {
        while (!sr.EndOfStream)
        {
            string[] line = sr.ReadLine().Split(" ");
            string username = line[0];
            DateTime instant = DateTime.Parse(line[1]);
            set.Add(new LogRecord(username, instant)); // não permite incluir elementos repetidos
            // Add() chama GetHashCode e Equals para verificar se elemento é repetido
            Console.WriteLine($"{username}, {instant}");
        }
        Console.WriteLine("Total users: " + set.Count);
    }
}
catch (IOException ex)
{
    Console.WriteLine(ex);
}