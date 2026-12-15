// Alexander Vargas | TDS-002 | Reloj.
using Comun;

internal static partial class Program
{
    private static void Reloj()
    {
        int totalSegundos = Entrada.Entero("Cantidad de segundos: ", 0);
        int horas = totalSegundos / 3600;
        int minutos = totalSegundos % 3600 / 60;
        int segundos = totalSegundos % 60;
        Console.WriteLine($"{horas} h, {minutos} min y {segundos} s");
    }
}
