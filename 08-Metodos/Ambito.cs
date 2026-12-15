// Alexander Vargas | TDS-002 | Ámbito de una variable local.
using Comun;

internal static partial class Program
{
    private static void Ambito()
    {
        int copia = ObtenerPuntaje();
        Console.WriteLine($"Valor recibido por return: {copia}");
        // Main tampoco tiene acceso a puntaje. Solo ObtenerPuntaje tiene esa variable local.
        // Escribir Console.WriteLine(puntaje) en Main produciría el error CS0103.
    }

    private static int ObtenerPuntaje()
    {
        int puntaje = 85;
        Console.WriteLine($"Valor dentro del método: {puntaje}");
        return puntaje;
    }
}
