// Alexander Vargas | TDS-002 | Arreglos.
using Comun;

internal static partial class Program
{
    private static void Main() => Entrada.Ejecutar(MostrarMenu);

    private static void MostrarMenu()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nArreglos");
            Console.WriteLine("1. Estadísticas de diez notas");
            Console.WriteLine("2. Búsqueda lineal");
            Console.WriteLine("3. Ordenamiento burbuja");
            Console.WriteLine("4. Invertir arreglo");
            Console.WriteLine("5. Matriz 3 × 3");
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 5);
            switch (opcion)
            {
                case 1: Estadisticas(); break;
                case 2: BuscarNombre(); break;
                case 3: CompararOrdenamientos(); break;
                case 4: MostrarInversion(); break;
                case 5: MostrarMatriz(); break;
            }
        } while (opcion != 0);
    }
}
