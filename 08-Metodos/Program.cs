// Alexander Vargas | TDS-002 | Métodos.
using Comun;

internal static partial class Program
{
    private static void Main() => Entrada.Ejecutar(MostrarMenu);

    private static void MostrarMenu()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nMétodos");
            Console.WriteLine("1. Factorial");
            Console.WriteLine("2. Número primo");
            Console.WriteLine("3. Máximo común divisor");
            Console.WriteLine("4. Potencia");
            Console.WriteLine("5. Áreas con sobrecarga");
            Console.WriteLine("6. Imprimir título");
            Console.WriteLine("7. Ámbito de variables");
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 7);
            switch (opcion)
            {
                case 1: ProbarFactorial(); break;
                case 2: ProbarPrimo(); break;
                case 3: ProbarMcd(); break;
                case 4: ProbarPotencia(); break;
                case 5: Areas(); break;
                case 6: Titulo(); break;
                case 7: Ambito(); break;
            }
        } while (opcion != 0);
    }
}
