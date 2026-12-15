// Alexander Vargas | TDS-002 | Paridad y signo.
using Comun;

internal static partial class Program
{
    private static void Paridad()
    {
        int numero = Entrada.Entero("Número entero: ");
        Console.WriteLine(numero % 2 == 0 ? "Par" : "Impar");
        string signo = numero > 0 ? "Positivo" : numero < 0 ? "Negativo" : "Cero";
        Console.WriteLine(signo);
    }
}
