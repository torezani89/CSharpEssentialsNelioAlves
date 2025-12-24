using ProductsImport.Entities;

Product produto1 = new Product("Tenis adidas Balance", 150);;
Console.WriteLine(produto1.PriceTag());

Product tenis1 = new ImportedProduct("Nike Air Force 1", 450.00, 10);
Product tenis2 = new ImportedProduct("Adidas Yeezy Boost 350", 800.00, 10);
Product tenis3 = new ImportedProduct("Jordan 1 Retro High", 650.00, 10);
Product tenis4 = new ImportedProduct("New Balance 550", 350.00, 10);
Product tenis5 = new ImportedProduct("Puma Suede Classic", 280.00, 10);

Product produtousado1 = new UseProduct("Tenis AllStar 1980 Celebration", 200, DateTime.Parse("12/01/2023"));
Product produtousado2 = new UseProduct("Tenis Adidas Milenium", 200, DateTime.Parse("01/02/2003"));
Product produtousado3 = new UseProduct("Tenis Nike 2000", 170, DateTime.Parse("01/10/2020"));
Product produtoUsado4 = new UseProduct("Nike Dunk Low Vintage", 350, DateTime.Parse("15/03/2022"));
Product produtoUsado5 = new UseProduct("Adidas Superstar Classic", 280, DateTime.Parse("20/07/2021"));

List<Product> produtosImportados = new List<Product>();
produtosImportados.AddRange(new[]  { tenis1, tenis2, tenis3, tenis4, tenis5 });

List<Product> produtosUsados = new List<Product>();
produtosUsados.AddRange(new[] { produtousado1, produtousado2, produtousado3, produtoUsado4, produtoUsado5});

Console.WriteLine("-------------------------");
Console.WriteLine("Lista de produtos importados:");
//foreach (Product produto in produtosImportados)
//{
//    Console.WriteLine(produto.PriceTag());
//}
// com for:
for (int i = 0; i < produtosImportados.Count; i++)
{
    Console.WriteLine(produtosImportados[i].PriceTag());
}

Console.WriteLine("-------------------------");
Console.WriteLine("Lista de produtos usados:");
foreach (Product produto in produtosUsados)
{
    Console.WriteLine(produto.PriceTag());
}



