
namespace Shape_Abstract_Classes.Entities
{
    abstract class Shape
    {
        public EnumColors Color { get; set; }

        public Shape(EnumColors color) {
            Color = color;
        }

        public abstract double Area (); // método abstrato
    }

}
