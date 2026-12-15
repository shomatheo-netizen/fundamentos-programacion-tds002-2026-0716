// Alexander Vargas | TDS-002 | Ordenamiento burbuja.
using Comun;

internal static partial class Program
{
    private static void CompararOrdenamientos()
    {
        int[] numeros = [5, -2, 9, 1, 5, 0, -8];
        int[] referencia = (int[])numeros.Clone();
        Console.WriteLine($"Antes: {string.Join(", ", numeros)}");

        for (int limite = numeros.Length - 1; limite > 0; limite--)
        {
            for (int i = 0; i < limite; i++)
            {
                if (numeros[i] > numeros[i + 1])
                {
                    int temporal = numeros[i];
                    numeros[i] = numeros[i + 1];
                    numeros[i + 1] = temporal;
                }
            }
        }

        Console.WriteLine($"Burbuja: {string.Join(", ", numeros)}");
        Array.Sort(referencia);
        Console.WriteLine($"Array.Sort: {string.Join(", ", referencia)}");
        Console.WriteLine($"Ambos resultados coinciden: {numeros.SequenceEqual(referencia)}");
    }
}
