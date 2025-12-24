using Interface_Abstract_Shape.Enums;
using Interface_Abstract_Shape.Interfaces;

namespace Interface_Abstract_Shape.Entities
{
    abstract class AbstractShape : IShape
    {
        public Color Color { get; set; }

        public abstract double Area();
    }
}
