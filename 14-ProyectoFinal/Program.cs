// Alexander Vargas | TDS-002 | Inventario de un colmado.
using Comun;

internal static partial class Program
{
    private static void Main() => Entrada.Ejecutar(Iniciar);

    private static void Iniciar()
    {
        Console.WriteLine("Inventario de un colmado");

        int opcion;
        do
        {
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Listar inventario");
            Console.WriteLine("3. Buscar por código");
            Console.WriteLine("4. Registrar entrada");
            Console.WriteLine("5. Registrar salida");
            Console.WriteLine("6. Ver resumen");
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 6);
            switch (opcion)
            {
                case 1: Registrar(); break;
                case 2: Listar(); break;
                case 3: Buscar(); break;
                case 4: MoverExistencias(true); break;
                case 5: MoverExistencias(false); break;
                case 6: MostrarResumen(); break;
            }
        } while (opcion != 0);

        Console.WriteLine("Inventario cerrado.");
    }
}
