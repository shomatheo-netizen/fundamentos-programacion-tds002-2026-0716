// Alexander Vargas | TDS-002 | Registro de estudiantes.
using Comun;

internal static class RegistroEstudiantes
{
    public static void Ejecutar()
    {
        List<string> nombres = new();
        List<int> notas = new();
        int opcion;
        do
        {
            Console.WriteLine("\n1. Agregar\n2. Buscar por nombre\n3. Promedio del grupo\n4. Aprobados\n0. Volver");
            opcion = Entrada.Entero("Opción: ", 0, 4);
            switch (opcion)
            {
                case 1: Agregar(nombres, notas); break;
                case 2: Buscar(nombres, notas); break;
                case 3: MostrarPromedio(notas); break;
                case 4: MostrarAprobados(nombres, notas); break;
            }
        } while (opcion != 0);
    }

    private static void Agregar(List<string> nombres, List<int> notas)
    {
        string nombre = Entrada.Texto("Nombre: ");
        int nota = Entrada.Entero("Nota: ", 0, 100);
        nombres.Add(nombre);
        notas.Add(nota);
        Console.WriteLine("Estudiante registrado.");
    }

    private static void Buscar(List<string> nombres, List<int> notas)
    {
        string consulta = Entrada.Texto("Nombre que deseas buscar: ");
        bool encontrado = false;
        for (int i = 0; i < nombres.Count; i++)
        {
            if (string.Equals(nombres[i], consulta, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"{nombres[i]}: {notas[i]}");
                encontrado = true;
            }
        }

        if (!encontrado)
            Console.WriteLine("No se encontró ese nombre.");
    }

    private static void MostrarPromedio(List<int> notas)
    {
        if (notas.Count == 0)
        {
            Console.WriteLine("Todavía no hay notas.");
            return;
        }

        long suma = 0;
        foreach (int nota in notas)
            suma += nota;
        Console.WriteLine($"Promedio del grupo: {(double)suma / notas.Count:F2}");
    }

    private static void MostrarAprobados(List<string> nombres, List<int> notas)
    {
        int cantidad = 0;
        for (int i = 0; i < notas.Count; i++)
        {
            if (notas[i] >= 70)
            {
                Console.WriteLine($"{nombres[i]}: {notas[i]}");
                cantidad++;
            }
        }
        Console.WriteLine($"Cantidad de aprobados: {cantidad}");
    }
}
