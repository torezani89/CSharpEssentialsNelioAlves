using System;
using System.Globalization;
namespace Course
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Entre os dados do produto:");

            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Preço: ");
            double preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Quantidade no estoque: ");
            int quantidade = int.Parse(Console.ReadLine());

            Produto pclassico = new Produto(); // construtor padrão
            pclassico.SetNome(nome); // abordagem clássica
            pclassico.SetPreco(preco);
            pclassico.SetQuantidade(quantidade);

            Produto p = new Produto(); // construtor padrão
            p.Nome = nome; // abordagem de properties {get; set}
            //p.Preco = preco; //erro de compila: properties Preco e Quantidade não têm método set
            //p.Quantidade = quantidade; // erro de compila

            Produto p2 = new Produto(nome, preco); // construtor de 2 args (quantidade tem valor padrão)

            Produto p3 = new Produto(nome, preco, quantidade);

            //Produto tv = new Produto { Nome = "TV", Preco = 500, Quantidade = 20 };
            //erro de compila: properties Preco e Quantidade não têm método set

            Produto tv = new Produto { Nome = "TV", teste = "ola" };
            //Produto.teste é public: pode setar diretamente
            //Produto._nome é private: seta através da property Nome->set{}

            Console.WriteLine($"Nome pclassico: {pclassico.GetNome()} - Preço: {pclassico.GetPreco()} - Quantidade: {pclassico.GetQuantidade()}");
            Console.WriteLine($"Nome p: {p.Nome} - Preço: {p.Preco} - Quantidade: {p.Quantidade}");
            Console.WriteLine($"Nome p2: {p2.Nome} - Preço: {p2.Preco} - Quantidade: {p2.Quantidade}");
            Console.WriteLine($"Nome p3: {p3.Nome} - Preço: {p3.Preco} - Quantidade: {p3.Quantidade}");
            Console.WriteLine($"Nome tv: {tv.Nome} - Preço: {tv.Preco} - Quantidade: {tv.Quantidade} - Teste: {tv.teste}");


            //Console.WriteLine();
            //Console.WriteLine("Dados do produto: " + p);
            //Console.WriteLine();
            //Console.Write("Digite o número de produtos a ser adicionado ao estoque: ");
            //int qte = int.Parse(Console.ReadLine());
            //p.AdicionarProdutos(qte);
            //Console.WriteLine();
            //Console.WriteLine("Dados atualizados: " + p);
            //Console.WriteLine();
            //Console.Write("Digite o número de produtos a ser removido do estoque: ");
            //qte = int.Parse(Console.ReadLine());
            //p.RemoverProdutos(qte);
            //Console.WriteLine();
            //Console.WriteLine("Dados atualizados: " + p);
        }
    }
}