namespace Generics_2.Services
{
    class CalculationService
    {
        public G Max<G>(List<G> list) where G : IComparable // permitir compare entre tipos genéricos
        {
            if (list.Count == 0)
            {
                throw new ArgumentException("A lista não pode estar vazia");
            }

            G max = list[0];
            for (int i = 1; i < list.Count; i++)
            {
                //if (list[i] > max) // erro de compilação: tipos genéricos não podem ser comparados com operadores lógicos
                if (list[i].CompareTo(max) > 0) // 0: igual; -1: menor; 1: maior
                // Product precisa implementar IComparable.CompareTo()
                {
                    max = list[i];
                }
            }
            return max;
        }
    }
}
