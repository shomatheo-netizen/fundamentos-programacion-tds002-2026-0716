// Alexander Vargas | TDS-002 | Precedencia de operadores.
using Comun;

internal static partial class Program
{
    private static void Precedencia()
    {
        Console.WriteLine($"5 + 3 * 2 = {5 + 3 * 2}");       // Multiplica 3 por 2 antes de sumar.
        Console.WriteLine($"(5 + 3) * 2 = {(5 + 3) * 2}");   // Los paréntesis hacen que 5 + 3 vaya primero.
        Console.WriteLine($"10 / 4 = {10 / 4}");           // Dos enteros dan un cociente entero.
        Console.WriteLine($"10 / 4.0 = {10 / 4.0:F1}");     // Un double produce una división real.
        Console.WriteLine($"10 % 4 = {10 % 4}");           // Sobra 2 después de dos grupos de 4.
    }
}
