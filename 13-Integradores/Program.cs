// Alexander Vargas | TDS-002 | Ejercicios integradores.
using Comun;

internal static partial class Program
{
    private static void Main() => Entrada.Ejecutar(MostrarMenu);

    private static void MostrarMenu()
    {
        int opcion;
        do
        {
            Console.WriteLine("\nEjercicios integradores");
            Console.WriteLine("1. Registro de estudiantes");
            Console.WriteLine("2. Ahorcado");
            Console.WriteLine("3. Analizador de texto");
            Console.WriteLine("0. Salir");
            opcion = Entrada.Entero("Opción: ", 0, 3);
            switch (opcion)
            {
                case 1: RegistroEstudiantes.Ejecutar(); break;
                case 2: Ahorcado.Ejecutar(); break;
                case 3: AnalizadorTexto.Ejecutar(); break;
            }
        } while (opcion != 0);
    }
}
