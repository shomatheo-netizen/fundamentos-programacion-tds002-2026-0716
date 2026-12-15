// Alexander Vargas | TDS-002 | Tabla de multiplicar.
using Comun;

internal static partial class Program
{
    private static void Tabla()
    {
        int numero = Entrada.Entero("Número entero: ");
        for (int factor = 1; factor <= 12; factor++)
            Console.WriteLine($"{numero} x {factor} = {(long)numero * factor}");
    }
}
