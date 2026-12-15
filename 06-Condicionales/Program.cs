// Alexander Vargas | TDS-002 | Estructuras de decisión.
using Comun;

internal static partial class Program
{
    private static void Main() => Entrada.Ejecutar(MostrarMenu);

    private static void MostrarMenu()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nEstructuras de decisión");
            Console.WriteLine("1. Calificación ITLA");
            Console.WriteLine("2. Menú de cafetería");
            Console.WriteLine("3. Clasificar triángulo");
            Console.WriteLine("4. Par, impar y signo");
            Console.WriteLine("5. Año bisiesto");
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 5);
            switch (opcion)
            {
                case 1: Calificacion(); break;
                case 2: Cafeteria(); break;
                case 3: Triangulo(); break;
                case 4: Paridad(); break;
                case 5: Bisiesto(); break;
            }
        } while (opcion != 0);
    }
}
