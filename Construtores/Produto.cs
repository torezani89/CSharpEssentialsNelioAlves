using System.Globalization;
namespace Course
{
    class Produto
    {
        private string _nome;
        private double _preco;
        private int _quantidade;
        public string teste = "teste"; // public: permite setar diretamente

        public Produto() { } // construtor padrão

        public Produto(string nome, double preco) // construtor de 2 args
        {
            _nome = nome;
            _preco = preco;
            _quantidade = 5; // valor padrão
        }

        public Produto(string nome, double preco, int quantidade) // construtor de 3 args
        {
            _nome = nome;
            _preco = preco;
            _quantidade = quantidade;
        }

        public string GetNome() // abordagem clássica: produto.GetNome()
        {
            return _nome;
        }

        public void SetNome(string nome) // abordagem clássica: produto.SetNome("Bruno")
        {
            _nome = nome;
        }

        public string Nome // property com get e set
        {
            get {  return _nome; } // pproduto.Nome
            set { if (value != null && value.Length > 1) _nome = value; } // produto.Nome = "Bruno"
        }

        public double GetPreco() // abordagem clássica
        {
            return _preco;
        }

        public void SetPreco(double preco) // abordagem clássica
        {
            _preco = preco;
        }

        public double Preco { get { return _preco; } } // property apenas com get (readonly)
        //p.Preco = 10.00 ==> erro de compila, pois não tem set

        public int GetQuantidade() // abordagem clássica
        {
            return _quantidade;
        }

        public void SetQuantidade(int quantidade) // abordagem clássica
        {
            _quantidade = quantidade;
        }

        public int Quantidade { get {  return _quantidade; } } // readonly

        public double ValorTotalEmEstoque()
        {
            return _preco * _quantidade;
        }
        public void AdicionarProdutos(int quantidade)
        {
            _quantidade += quantidade;
        }
        public void RemoverProdutos(int quantidade)
        {
            _quantidade -= quantidade;
        }
        public override string ToString()
        {
            return _nome
            + ", $ "
            + _preco.ToString("F2", CultureInfo.InvariantCulture)
            + ", "
            + _quantidade
            + " unidades, Total: $ "
            + ValorTotalEmEstoque().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}