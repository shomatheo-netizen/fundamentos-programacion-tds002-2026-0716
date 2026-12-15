// Alexander Vargas | TDS-002 | Menú de cafetería.
using Comun;

internal static partial class Program
{
    private static void Cafeteria()
    {
        Console.WriteLine("1. Café (RD$ 40)     2. Jugo (RD$ 65)     3. Agua (RD$ 25)");
        Console.WriteLine("4. Sándwich (RD$ 120)     5. Empanada (RD$ 55)");
        int opcion = Entrada.Entero("Producto: ");
        decimal precio;

        switch (opcion)
        {
            case 1: precio = 40m; break;
            case 2: precio = 65m; break;
            case 3: precio = 25m; break;
            case 4: precio = 120m; break;
            case 5: precio = 55m; break;
            default:
                Console.WriteLine("Opción inválida.");
                return;
        }

        int cantidad = Entrada.Entero("Cantidad: ", 1);
        Console.WriteLine($"Total: RD$ {precio * cantidad:F2}");
    }
}
