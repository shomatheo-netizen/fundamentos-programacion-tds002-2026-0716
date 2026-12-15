// Alexander Vargas | TDS-002 | Búsqueda lineal.
using Comun;

internal static partial class Program
{
    private static void BuscarNombre()
    {
        string[] nombres = ["Ana", "Luis", "María", "José", "Elena", "David", "Sofía", "Carlos"];
        Console.WriteLine($"Nombres disponibles: {string.Join(", ", nombres)}");
        string nombre = Entrada.Texto("Nombre que deseas buscar: ");

        for (int i = 0; i < nombres.Length; i++)
        {
            if (string.Equals(nombres[i], nombre, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Encontrado en la posición {i + 1} (índice {i}).");
                return;
            }
        }

        Console.WriteLine("Ese nombre no está en el arreglo.");
    }
}
