// Alexander Vargas | TDS-002 | Break y continue.
using Comun;

internal static partial class Program
{
    private static void Saltos()
    {
        for (int numero = 1; numero <= 50; numero++)
        {
            if (numero > 30 && numero % 7 == 0)
                break;
            if (numero % 3 == 0)
                continue;
            Console.Write($"{numero} ");
        }
        Console.WriteLine();
    }
}
