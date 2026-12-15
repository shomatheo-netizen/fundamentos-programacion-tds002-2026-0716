// Alexander Vargas | TDS-002 | Programas secuenciales.
using Comun;

internal static partial class Program
{
    private static void Main() => Entrada.Ejecutar(MostrarMenu);

    private static void MostrarMenu()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nProgramas secuenciales");
            Console.WriteLine("1. Temperatura");
            Console.WriteLine("2. Área y perímetro");
            Console.WriteLine("3. Cambio de moneda");
            Console.WriteLine("4. Saludo personalizado");
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 4);
            switch (opcion)
            {
                case 1: Temperatura(); break;
                case 2: Geometria(); break;
                case 3: Cambio(); break;
                case 4: Saludo(); break;
            }
        } while (opcion != 0);
    }
}
