// Alexander Vargas | TDS-002 | Filtros de una lista de números.
using Comun;

internal static partial class Program
{
    private static void FiltrarNumeros()
    {
        List<int> numeros = new();
        List<int> pares = new();
        List<int> mayores = new();

        for (int i = 0; i < 15; i++)
            numeros.Add(Random.Shared.Next(1, 101));

        foreach (int numero in numeros)
        {
            if (numero % 2 == 0)
                pares.Add(numero);
            if (numero > 50)
                mayores.Add(numero);
        }

        Console.WriteLine($"Originales ({numeros.Count}): {string.Join(", ", numeros)}");
        Console.WriteLine($"Pares ({pares.Count}): {string.Join(", ", pares)}");
        Console.WriteLine($"Mayores a 50 ({mayores.Count}): {string.Join(", ", mayores)}");
    }
}
