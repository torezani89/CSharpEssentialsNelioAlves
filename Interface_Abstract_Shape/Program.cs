// See https://aka.ms/new-console-template for more information

using Interface_Abstract_Shape.Entities;
using Interface_Abstract_Shape.Enums;
using Interface_Abstract_Shape.Interfaces;

IShape circle = new Circle(Color.Black, 4.0);
Console.WriteLine(circle.ToString());

IShape rectangle = new Rectangle(Color.White, 3.0, 4.0);
Console.WriteLine(rectangle.ToString());
