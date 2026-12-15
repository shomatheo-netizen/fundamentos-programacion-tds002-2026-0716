// Alexander Vargas | TDS-002 | Operadores en acción.
using Comun;

internal static partial class Program
{
    private static void Operadores()
    {
        long primero = Entrada.Entero("Primer entero: ");
        long segundo = Entrada.Entero("Segundo entero: ");

        Console.WriteLine($"Suma: {primero + segundo}");
        Console.WriteLine($"Resta: {primero - segundo}");
        Console.WriteLine($"Multiplicación: {primero * segundo}");

        if (segundo == 0)
            Console.WriteLine("El segundo número debe ser distinto de cero para dividir o calcular el módulo.");
        else
        {
            Console.WriteLine($"División entera: {primero / segundo}");
            Console.WriteLine($"División real: {(double)primero / segundo:F4}");
            Console.WriteLine($"Módulo: {primero % segundo}");
        }

        Console.WriteLine($"{primero} > {segundo}: {primero > segundo}");
        Console.WriteLine($"{primero} == {segundo}: {primero == segundo}");
        Console.WriteLine($"{primero} != {segundo}: {primero != segundo}");
        Console.WriteLine($"Ambos son positivos: {primero > 0 && segundo > 0}");
        Console.WriteLine($"Al menos uno es positivo: {primero > 0 || segundo > 0}");
    }
}
