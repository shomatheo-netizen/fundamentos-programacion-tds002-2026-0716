/*
 * Nombre: Alexander Vargas
 * Fecha: 14/12/2026
 * Descripción: imprime una tarjeta de presentación en la consola.
 */
namespace _01_HolaMundo;

class Program
{
    static void Main()
    {
        // Dibuja el borde superior de la tarjeta.
        Console.WriteLine("============================================================");

        // Presenta los datos del estudiante dentro del marco.
        Console.WriteLine($"| {"Nombre: Alexander Vargas",-56} |");
        Console.WriteLine($"| {"Matrícula: 2026-0716",-56} |");
        Console.WriteLine($"| {"Carrera: Ciberseguridad",-56} |");
        Console.WriteLine($"| {"Me interesa aprender a proteger sistemas y datos.",-56} |");

        // Cierra el marco por debajo de la frase.
        Console.WriteLine("============================================================");
    }
}
