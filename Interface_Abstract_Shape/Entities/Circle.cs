using Interface_Abstract_Shape.Enums;

namespace Interface_Abstract_Shape.Entities
{
    class Circle : AbstractShape
    {
        public double Radius { get; set; }

        public Circle(Color color, double radius)
        {
            Color = color;
            Radius = radius;
        }

        public override double Area()
        {
            return Math.PI * Math.Pow(Radius, 2);
        }

        public override string ToString()
        {
            return $"Circle color: {Color}, radius: {Radius.ToString("F2")}, area: {Area().ToString("F2")}, ";
        }
    }
}
