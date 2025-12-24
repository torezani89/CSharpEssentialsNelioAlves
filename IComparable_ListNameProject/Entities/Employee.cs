
using System.Globalization;

namespace IComparable_ListNameProject.Entities
{
    class Employee : IComparable
    {
        public string Name{ get; set; }
        public double Salary { get; set; }
        public Employee(string csvEmployee)
            {
                string[] vect = csvEmployee.Split(',');
                Name = vect[0];
                Salary = double.Parse(vect[1]);
            }

        public override string ToString()
        {
            return $"Name: {Name}, Salary: {Salary.ToString("F2")}";
        }

        // implementação do método CompareTo() de IComparable
        // Comparar e ordenar objs do mesmo tipo.
        public int CompareTo(object? obj)
        {
            if (!(obj is Employee))
            {
                throw new ArgumentException("Comparing Error: argumet is not an Employee!");
            }
            Employee e = (Employee)obj;
            return Salary.CompareTo(e.Salary); // -1 menor, 0 igual, 1 maior
            //return Name.CompareTo(e.Name); // ordenar por nome 
        }
    }

}
