
namespace Shape_Abstract_Classes.Entities
{
    class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle (EnumColors color, double radius)
            : base(color)
        { 
            Radius = radius;
        }

        public override double Area()
        {
            return Math.PI * Math.Pow(Radius, 2);
        }
    }
}
