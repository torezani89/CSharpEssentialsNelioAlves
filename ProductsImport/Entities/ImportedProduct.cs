
namespace ProductsImport.Entities
{
    class ImportedProduct : Product
    {
        public double CustomsFee { get; set; }

        public ImportedProduct(string name, double price, double customsFee)
            : base(name, price) // constructor da  classe pai
        {
            CustomsFee = customsFee;
        }

        public override string PriceTag()
        {
            //return $"{Name} $ {Price:F2} (Customs fee: {CustomsFee:F2} percent): Total Price ${TotalPrice()}";
            return base.PriceTag() + ", " + 
                $"(Customs fee: {CustomsFee:F2} percent): Total Price ${TotalPrice():F2}";
        }

        public override double TotalPrice() // sobrescreve método da classe pai
        {
            return Price += Price * CustomsFee/100;
        }
    }

}
