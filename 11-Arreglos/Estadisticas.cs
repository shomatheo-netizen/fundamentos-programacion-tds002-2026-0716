// Alexander Vargas | TDS-002 | Estadísticas de diez notas.
using Comun;

internal static partial class Program
{
    private static void Estadisticas()
    {
        int[] notas = new int[10];
        for (int i = 0; i < notas.Length; i++)
            notas[i] = Entrada.Entero($"Nota {i + 1}: ", 0, 100);

        int suma = 0;
        int mayor = notas[0];
        int menor = notas[0];
        foreach (int nota in notas)
        {
            suma += nota;
            mayor = Math.Max(nota, mayor);
            menor = Math.Min(nota, menor);
        }

        double promedio = (double)suma / notas.Length;
        int superiores = 0;
        foreach (int nota in notas)
        {
            if (nota > promedio)
                superiores++;
        }

        Console.WriteLine($"Promedio: {promedio:F2} | Mayor: {mayor} | Menor: {menor}");
        Console.WriteLine($"Notas por encima del promedio: {superiores}");
    }
}
