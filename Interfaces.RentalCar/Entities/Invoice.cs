
namespace Interfaces.RentalCar.Entities
{
    class Invoice
    {
        public double BasicPayment { get; set; }
        public double Tax { get; set; }

        public Invoice(double basicPayments, double tax)
        {
            BasicPayment = basicPayments;
            Tax = tax;
        }

        public double TotalPayment // prop calculada
        {
            get { return BasicPayment + Tax; }
        }

        public override string ToString()
        {
            return "Basic payment: "
                + BasicPayment.ToString("F2")
                + "\nTax: "
                + Tax.ToString("F2")
                +"\nTotal payment: "
                + TotalPayment.ToString("F2");
        }
    }
}
