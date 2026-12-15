// Alexander Vargas | TDS-002 | Sistema de registro de notas.
using Comun;

internal static partial class Program
{
    private static void RegistroNotas()
    {
        int cantidad = 0;
        long suma = 0;
        int mayor = 0;
        int menor = 100;
        int opcion;

        do
        {
            MostrarMenuNotas();
            opcion = LeerEntero("Opción: ");
            switch (opcion)
            {
                case 1: RegistrarNota(ref cantidad, ref suma, ref mayor, ref menor); break;
                case 2: MostrarResumen(cantidad, suma, mayor, menor); break;
                case 0: Volver(); break;
                default: Console.WriteLine("Opción inválida."); break;
            }
        } while (opcion != 0);
    }

    private static void MostrarMenuNotas()
    {
        Console.WriteLine("\n1. Registrar nota\n2. Ver resumen\n0. Volver");
    }

    private static void RegistrarNota(ref int cantidad, ref long suma, ref int mayor, ref int menor)
    {
        int nota;
        do
        {
            nota = LeerEntero("Nota del 0 al 100: ");
            if (nota < 0 || nota > 100)
                Console.WriteLine("La nota debe estar entre 0 y 100.");
        } while (nota < 0 || nota > 100);

        cantidad++;
        suma += nota;
        mayor = Math.Max(nota, mayor);
        menor = Math.Min(nota, menor);
        Console.WriteLine("Nota registrada.");
    }

    private static void MostrarResumen(int cantidad, long suma, int mayor, int menor)
    {
        if (cantidad == 0)
        {
            Console.WriteLine("Aún no hay notas.");
            return;
        }

        Console.WriteLine($"Cantidad: {cantidad} | Promedio: {(double)suma / cantidad:F2} | Mayor: {mayor} | Menor: {menor}");
    }
}
