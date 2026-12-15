// Alexander Vargas | TDS-002 | Listas genéricas.
using Comun;

internal static partial class Program
{
    private static void Main() => Entrada.Ejecutar(MostrarMenu);

    private static void MostrarMenu()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nListas genéricas");
            Console.WriteLine("1. Lista de tareas");
            Console.WriteLine("2. Arreglo y lista de nombres");
            Console.WriteLine("3. Filtros de números");
            Console.WriteLine("4. Palabras sin repetir");
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 4);
            switch (opcion)
            {
                case 1: ListaTareas(); break;
                case 2: ArregloYLista(); break;
                case 3: FiltrarNumeros(); break;
                case 4: PalabrasUnicas(); break;
            }
        } while (opcion != 0);
    }
}
