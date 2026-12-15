// Alexander Vargas | TDS-002 | Ciclos.
using Comun;

internal static partial class Program
{
    private static void Main() => Entrada.Ejecutar(MostrarMenu);

    private static void MostrarMenu()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nCiclos");
            Console.WriteLine("1. Tabla de multiplicar");
            Console.WriteLine("2. Menú que no muere");
            Console.WriteLine("3. Adivina el número");
            Console.WriteLine("4. Pirámide");
            Console.WriteLine("5. Break y continue");
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 5);
            switch (opcion)
            {
                case 1: Tabla(); break;
                case 2: MenuOperaciones(); break;
                case 3: Adivinar(); break;
                case 4: Piramide(); break;
                case 5: Saltos(); break;
            }
        } while (opcion != 0);
    }
}
