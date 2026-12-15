// Alexander Vargas | TDS-002 | Métodos void.
using Comun;

internal static partial class Program
{
    private static void Titulo()
    {
        ImprimirTitulo(Entrada.Texto("Título: "));
    }

    private static void ImprimirLinea(char c, int n)
    {
        for (int i = 0; i < n; i++)
            Console.Write(c);
        Console.WriteLine();
    }

    private static void ImprimirTitulo(string t)
    {
        ImprimirLinea('=', t.Length + 4);
        Console.WriteLine($"| {t} |");
        ImprimirLinea('=', t.Length + 4);
    }
}
