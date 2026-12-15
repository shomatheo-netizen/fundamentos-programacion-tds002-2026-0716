// Alexander Vargas | TDS-002 | Variables y operadores.
using Comun;

internal static partial class Program
{
    private static void Main() => Entrada.Ejecutar(MostrarMenu);

    private static void MostrarMenu()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nVariables y operadores");
            Console.WriteLine("1. Ficha de datos");
            Console.WriteLine("2. Operadores en acción");
            Console.WriteLine("3. Precedencia");
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 3);
            switch (opcion)
            {
                case 1: Ficha(); break;
                case 2: Operadores(); break;
                case 3: Precedencia(); break;
            }
        } while (opcion != 0);
    }
}
