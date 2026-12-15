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
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 0);
        } while (opcion != 0);

        Console.WriteLine("Inventario cerrado.");
    }
}
