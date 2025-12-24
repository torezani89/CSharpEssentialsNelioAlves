// See https://aka.ms/new-console-template for more information

Console.WriteLine("Digite o número de dimensões da matriz");
int n = int.Parse(Console.ReadLine());

int[,] mat = new int[n, n];

for (int i = 0; i < n; i++)
{
    for(int j = 0; j < n; j++) {  
        Console.WriteLine($"Digite o número que será alocado na posição ({i}, {j}) da matriz");
        int numero = int.Parse(Console.ReadLine());
        mat[i, j] = numero; 
    }
}

//Console.WriteLine(mat); // saída: System.Int32[,]

for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++) { Console.Write($"{mat[i, j]}, "); }
    Console.WriteLine();
}

Console.Write("Numeros da diagonal principal: ");
for (int i = 0; i < n; i++)
{
    Console.Write($"{mat[i, i]}, ");
}

int negativos = 0;
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++) {
        if(mat[i, j] < 0) negativos += 1;
    }
}
Console.WriteLine($"Quantidade de numeros negativos: {negativos}");
