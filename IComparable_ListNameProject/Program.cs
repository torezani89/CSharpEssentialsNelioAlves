//string path = @"c:\Users\Bruno\Downloads\in.text";
using IComparable_ListNameProject.Entities;

string path = "C:\\Users\\Bruno\\AppData\\Local\\Temp\\in.txt";

try
{
    using (StreamReader sr = File.OpenText(path))
    {
        List<Employee> list = new List<Employee>();
        while (!sr.EndOfStream) {
            list.Add(new Employee(sr.ReadLine()));
        }
        list.Sort();
        foreach(Employee emp in list)
        {
            Console.WriteLine(emp);
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex);
}
