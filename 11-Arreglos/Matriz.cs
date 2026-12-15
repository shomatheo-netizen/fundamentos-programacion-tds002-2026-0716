// Alexander Vargas | TDS-002 | Matriz y diagonal principal.
using Comun;

internal static partial class Program
{
    private static void MostrarMatriz()
    {
        int[,] matriz = new int[3, 3];
        for (int fila = 0; fila < matriz.GetLength(0); fila++)
        {
            for (int columna = 0; columna < matriz.GetLength(1); columna++)
                matriz[fila, columna] = Entrada.Entero($"Fila {fila + 1}, columna {columna + 1}: ");
        }

        long diagonal = 0;
        Console.WriteLine("Matriz:");
        for (int fila = 0; fila < matriz.GetLength(0); fila++)
        {
            for (int columna = 0; columna < matriz.GetLength(1); columna++)
                Console.Write($"{matriz[fila, columna],12}");
            Console.WriteLine();
            diagonal += matriz[fila, fila];
        }
        Console.WriteLine($"Suma de la diagonal principal: {diagonal}");
    }
}
