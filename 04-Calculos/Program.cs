// Alexander Vargas | TDS-002 | Cálculos y formato.
using Comun;

internal static partial class Program
{
    private static void Main() => Entrada.Ejecutar(MostrarMenu);

    private static void MostrarMenu()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nCálculos y formato");
            Console.WriteLine("1. Factura de colmado");
            Console.WriteLine("2. Nómina simple");
            Console.WriteLine("3. Reloj");
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 3);
            switch (opcion)
            {
                case 1: Factura(); break;
                case 2: Nomina(); break;
                case 3: Reloj(); break;
            }
        } while (opcion != 0);
    }
}
