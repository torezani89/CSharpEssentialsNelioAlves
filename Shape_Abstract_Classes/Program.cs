using Shape_Abstract_Classes.Entities;
using System.Globalization;

//Shape retangulo = new Rectangle(EnumColors.Red, 6.0, 5.0);

//double areaRetangulo = retangulo.Area();
//Console.WriteLine($"retangulo: {areaRetangulo}");

//Shape circulo = new Circle(EnumColors.Blue, 3.5);
//double areaCirculo = circulo.Area();
//Console.WriteLine($"circulo: {areaCirculo.ToString("F2")}");

List<Shape> list = new List<Shape>(); // armazenar Rectangles e Circles

Console.Write("Enter he number of shapes: ");
int n = int.Parse(Console.ReadLine());

for (int i = 0; i < n; i++)
{
    Console.WriteLine($"Shape figure #{i + 1} data:");
    Console.Write("Rectangle or Circle (r/c)? ");
    char ch = char.Parse(Console.ReadLine());
    Console.Write("Color (Black/Blue/Red): ");
    EnumColors color = Enum.Parse<EnumColors>(Console.ReadLine());
    if (ch =='r')
    {
        Console.Write("Width: ");
        double width = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        Console.Write("Height: ");
        double heitght = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        list.Add(new Rectangle(color, width, heitght));
    }
    else
    {
        Console.Write("Radius: ");
        double radius = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        list.Add(new Circle(color, radius));
    }
}

Console.WriteLine();
Console.WriteLine("SHAPE AREAS:");
foreach (Shape shape in list) //Rectangle e Circle também são obj Shape
{
    Console.WriteLine(shape.Area().ToString("F2"));
}