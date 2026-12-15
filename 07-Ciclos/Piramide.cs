// Alexander Vargas | TDS-002 | Pirámide.
using Comun;

internal static partial class Program
{
    private static void Piramide()
    {
        int altura = Entrada.Entero("Altura de 1 a 35: ", 1, 35);
        for (int fila = 1; fila <= altura; fila++)
        {
            for (int espacio = 0; espacio < altura - fila; espacio++)
                Console.Write(' ');
            for (int estrella = 0; estrella < 2 * fila - 1; estrella++)
                Console.Write('*');
            Console.WriteLine();
        }
    }
}
