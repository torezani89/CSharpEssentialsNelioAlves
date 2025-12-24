
namespace Generics_2.Entities
{
    class Product : IComparable
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(string name, double price)
        {
            Name = name;
            Price = price;
        }

        public override string ToString()
        {
            return $"Name: {Name}, preço: {Price.ToString("F2")}";
        }

        public int CompareTo(object? obj)
        {
            if (!(obj is Product))
            //compilador só verifica o tipo, mas não faz a conversão automática para Product
            {
                throw new ArgumentException("Compare error: argument is not a Product");
            }

            Product other = (Product)obj; // conversão
            return Price.CompareTo(other.Price);
        }
    }
}
