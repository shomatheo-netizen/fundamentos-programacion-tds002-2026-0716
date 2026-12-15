// Alexander Vargas | TDS-002 | Modularidad y validación.
using Comun;

internal static partial class Program
{
    private static void Main()
    {
        Entrada.Ejecutar(() =>
        {
            int opcion;
            do
            {
                Console.WriteLine("\n1. Menú de operaciones\n2. Registro de notas\n0. Salir");
                opcion = LeerEntero("Opción: ");
                switch (opcion)
                {
                    case 1: MenuOperaciones(); break;
                    case 2: RegistroNotas(); break;
                    case 0: break;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            } while (opcion != 0);
        });
    }

    private static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine() ?? throw new EndOfStreamException();
            if (int.TryParse(entrada, out int numero))
                return numero;
            Console.WriteLine("Escribe un número entero válido.");
        }
    }
}
