using Interface_Abstract_Shape.Enums;

namespace Interface_Abstract_Shape.Entities
{
    class Rectangle : AbstractShape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(Color color, double width, double height)
        {
            Color = color;
            Width = width;
            Height = height;
        }

        public override double Area()
        {
            return Width * Height;
        }

        public override string ToString()
        {
            return $"Rectangle color: {Color}, width: {Width.ToString("F2")}, height: {Height.ToString("F2")}, " +
                $" area: {Area().ToString("F2")}, "; ;
        }
    }
}
