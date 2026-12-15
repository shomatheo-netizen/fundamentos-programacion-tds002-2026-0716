// Alexander Vargas | TDS-002 | Menú que no muere.
using Comun;

internal static partial class Program
{
    private static void MenuOperaciones()
    {
        int opcion;
        do
        {
            Console.WriteLine("\n1. Sumar dos números");
            Console.WriteLine("2. Ver si un número es primo");
            Console.WriteLine("0. Salir de este menú");
            opcion = Entrada.Entero("Opción: ", 0, 2);

            if (opcion == 1)
            {
                int primero = Entrada.Entero("Primer número: ");
                int segundo = Entrada.Entero("Segundo número: ");
                Console.WriteLine($"Suma: {(long)primero + segundo}");
            }
            else if (opcion == 2)
            {
                int numero = Entrada.Entero("Número: ");
                bool primo = numero >= 2;
                int divisor = 2;
                while (primo && divisor <= numero / divisor)
                {
                    primo = numero % divisor != 0;
                    divisor++;
                }
                Console.WriteLine(primo ? "Es primo." : "No es primo.");
            }
        } while (opcion != 0);
    }
}
