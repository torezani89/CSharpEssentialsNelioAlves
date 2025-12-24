using Linq_Project.Entities;

static void Print<T> (string message, IEnumerable<T> collection)
{
    Console.WriteLine (message);
    foreach (T obj in collection) Console.WriteLine(obj?.ToString());
    Console.WriteLine();
}

Category c1 = new Category(1, "Tools", 2);
Category c2 = new Category(2, "Computer", 1);
Category c3 = new Category(3, "Electronics", 1);

List<Product> products = new List<Product>() {
    new Product(1, "Computer", 1100.00, c2),
    new Product(2, "Hammer", 90, c1),
    new Product(3, "TV", 1700.00, c3),
    new Product(4, "Notebook", 2500.00, c2),
    new Product(5, "Screwdriver", 45.00, c1),
    new Product(6, "Tablet", 800.00, c3),
    new Product(7, "Wrench", 75.00, c1),
    new Product(8, "Smartphone", 1200.00, c3),
    new Product(9, "Monitor", 600.00, c2),
    new Product(10, "Pliers", 55.00, c1),
    new Product(11, "Headphones", 350.00, c3),
    new Product(12, "Mouse", 120.00, c2)
};

IEnumerable<Product> filter1 = products.Where(x => x.Category.Tier == 1 && x.Price < 900);
//foreach (Product product in filter1) Console.WriteLine(product.ToString());
Print("TIE 1 AND PRICE < 900:", filter1);

IEnumerable<string> filter2 = products.Where(x => x.Category.Name == "Tools").Select(x => x.Name);
// retornar apenas o Name (string)
Print("CATEGORY TOOLS:", filter2);

var filter3 = products
                    .Where(x => x.Name.StartsWith('C'))
                    .Select(x => new { x.Name, x.Price,  CategoryName = x.Category.Name});
Print("NAMES STARTED WITH 'C' AND ANONYMOUS OBJECT:", filter3);

IEnumerable<Product> filter4 = products.Where(x => x.Category.Tier == 1).OrderBy(x => x.Price)
            .ThenBy(x => x.Name); // OrderBy(); OrderByDescending()
Print("TIER 1 ORDERED BY PRICE AND NAME", filter4);

IEnumerable<Product> filter5 = filter4.Skip(2).Take(4);
Print("SKIP 2, TAKE 4:", filter5);

Product first = products.First();
Console.WriteLine("First element: " + first);
// First: erro em tempo de execução se aplicado numa lista vazia.

Product? firstOrDefault = products.Where(x => x.Price > 90000).FirstOrDefault();
// FirstOrDefault: retorna nulo, se a lista for vazia.
Console.WriteLine("FirstOrDefault element (null):" + firstOrDefault);
Console.WriteLine();

IEnumerable<Product> singleList = products.Where(x => x.Id == 3); // retorna uma lista com um elemento
Console.WriteLine("Where(x.Id == 3) retorna lista de um elemento: " + singleList);
Console.WriteLine();

Product? singleElement = products.Where(x => x.Id == 3).SingleOrDefault();
// retorna apenas o obj Product de id=3 ou nulo
Console.WriteLine("Where(x.Id == 3).SingleOrDefault: " + singleElement);
Console.WriteLine();

double maxPrice = products.Max(x => x.Price);
Console.WriteLine("Max Price: " + maxPrice);
Console.WriteLine();

//var maxProduct = products.Max();
// System.ArgumentException: 'At least one object must implement IComparable.'

double priceSum = products.Where(x => x.Category.Id == 1).Sum(x => x.Price);
Console.WriteLine("Category 1 Sum prices: " + priceSum);
Console.WriteLine();

double average = products.Where(x => x.Category.Id == 3).Average(x => x.Price);
Console.WriteLine("Category 3 Average Price: " + average);
Console.WriteLine();

double avrgEmpty = products.Where(x => x.Category.Id == 5)
    .Select(x => x.Price).DefaultIfEmpty(0.0).Average();
Console.WriteLine("Average Empty Collection: " + avrgEmpty);
Console.WriteLine();

double agregatte = products.Where(x => x.Category.Id == 1).Select(x => x.Price)
        .Aggregate((x,y) => x + y); // soma utilizando agregatte ao invés de Sum
Console.WriteLine("Sum prices Category 1 with Agregatte: " + agregatte);
Console.WriteLine();

double agrttEmpty = products.Where(x => x.Category.Id == 5).Select(x => x.Price) // collection vazia
        .Aggregate(0.0, (x, y) => x + y); // result padrão: 0.0
Console.WriteLine("Sum prices Empty Collection with Agregatte: " + agrttEmpty);
Console.WriteLine();

IEnumerable<IGrouping<Category, Product>> groups = products.GroupBy(x => x.Category);
foreach (IGrouping<Category, Product> group in groups)
{
    Console.WriteLine($"Category {group.Key.Name}: ");
    foreach (Product p in group)
    {
        Console.WriteLine(p);
    }
    Console.WriteLine();
}









