// Alexander Vargas | TDS-002 | Copiar un arreglo en orden inverso.
using Comun;

internal static partial class Program
{
    private static void MostrarInversion()
    {
        int cantidad = Entrada.Entero("Cantidad de números: ", 1, 100);
        int[] numeros = new int[cantidad];
        for (int i = 0; i < numeros.Length; i++)
            numeros[i] = Entrada.Entero($"Número {i + 1}: ");

        Console.WriteLine($"Original: {string.Join(", ", numeros)}");
        Console.WriteLine($"Invertido: {string.Join(", ", Invertir(numeros))}");
    }

    private static int[] Invertir(int[] arr)
    {
        int[] copia = new int[arr.Length];
        for (int i = 0; i < arr.Length; i++)
            copia[i] = arr[arr.Length - 1 - i];
        return copia;
    }
}
