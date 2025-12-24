
using Interface_Abstract_Shape.Enums;

namespace Interface_Abstract_Shape.Entities
{
    abstract class Shape
    {
        public Color Color { get; set; } // prop
        public abstract double Area(); // método abstrato
    }
}
