
namespace ProductsImport.Entities
{
    class UseProduct : Product // Herança
    {
        public DateTime ManufactureDate { get; set; }

        public UseProduct(string name, double price, DateTime manufactureDate)
            : base(name, price) // constructor classe pai
        {
            ManufactureDate = manufactureDate;
        }

        public override string PriceTag() // sobrescreve método da classe pai
        {
            return $"{Name} - $ {Price:F2} - Data de Fabricação: {ManufactureDate:dd/MM/yyyy}";
        }
    }

}
