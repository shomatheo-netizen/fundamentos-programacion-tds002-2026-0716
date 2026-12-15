// Alexander Vargas | TDS-002 | Calificación ITLA.
using Comun;

internal static partial class Program
{
    private static void Calificacion()
    {
        int nota = Entrada.Entero("Nota entre 0 y 100: ", 0, 100);
        string letra;
        if (nota >= 90)
            letra = "A";
        else if (nota >= 80)
            letra = "B";
        else if (nota >= 70)
            letra = "C";
        else
            letra = "F";

        string resultado = nota >= 70 ? "Aprobó" : "Reprobó";
        Console.WriteLine($"Calificación: {letra}. {resultado}.");
    }
}
