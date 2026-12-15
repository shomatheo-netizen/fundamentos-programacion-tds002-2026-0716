// Alexander Vargas | TDS-002 | Menú de operaciones refactorizado.
using Comun;

internal static partial class Program
{
    private static void MenuOperaciones()
    {
        int opcion;
        do
        {
            MostrarMenuOperaciones();
            opcion = LeerEntero("Opción: ");
            switch (opcion)
            {
                case 1: Sumar(); break;
                case 2: MostrarSiEsPrimo(); break;
                case 0: Volver(); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        } while (opcion != 0);
    }

    private static void MostrarMenuOperaciones()
    {
        Console.WriteLine("\n1. Sumar dos números\n2. Ver si un número es primo\n0. Volver");
    }

    private static void Sumar()
    {
        int a = LeerEntero("Primer número: ");
        int b = LeerEntero("Segundo número: ");
        Console.WriteLine($"Suma: {(long)a + b}");
    }

    private static void MostrarSiEsPrimo()
    {
        int numero = LeerEntero("Número: ");
        bool primo = numero >= 2;
        for (int divisor = 2; primo && divisor <= numero / divisor; divisor++)
            primo = numero % divisor != 0;
        Console.WriteLine(primo ? "Es primo." : "No es primo.");
    }

    private static void Volver() => Console.WriteLine("Volviendo al menú de temas.");
}
