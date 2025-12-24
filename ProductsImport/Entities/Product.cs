
namespace ProductsImport.Entities
{
    class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        
        public Product (string name, double price) {
            Name = name;
            Price = price;
        }

        public virtual string PriceTag() // virtual: método que permite ser sobrescrito pelas classes derivadas
        {
            //return $"{Name} $ {Price:F2}";
            return $"{Name}, $ {TotalPrice():F2}";
        }

        public virtual double TotalPrice()
        {
            return Price;
        }
    }

}
