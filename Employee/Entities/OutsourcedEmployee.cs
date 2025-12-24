
namespace Employee.Entities
{
    class OutsourcedEmployee : CommonEmployee // Herança
    {
        private double _additionalCharge { get; set; }

        public OutsourcedEmployee(string name, int hours, double valuePerHour, double additional)
            : base(name, hours, valuePerHour) // constructor da classe pai
            {
                _additionalCharge = additional;
            }

        public override double Payment() // sobrescreve método Payment() da classe pai
        {
            return base.Payment() + _additionalCharge * 1.1;
            // base.Payment() refere-se ao método Payment() da classe pai
            // pagamento do CommonEmployee + despesa adicional acrescida de 10%
        }

    }

}
