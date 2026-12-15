// Alexander Vargas | TDS-002 | Lista de tareas.
using Comun;

internal static partial class Program
{
    private static void ListaTareas()
    {
        List<string> tareas = new();
        int opcion;
        do
        {
            Console.WriteLine("\n1. Agregar\n2. Eliminar\n3. Marcar como hecha\n4. Listar\n0. Volver");
            opcion = Entrada.Entero("Opción: ", 0, 4);

            switch (opcion)
            {
                case 1:
                    tareas.Add(Entrada.Texto("Nueva tarea: "));
                    break;
                case 2:
                    if (ElegirTarea(tareas, out int paraEliminar))
                        tareas.RemoveAt(paraEliminar);
                    break;
                case 3:
                    if (ElegirTarea(tareas, out int paraMarcar) && !tareas[paraMarcar].StartsWith("[x] "))
                        tareas[paraMarcar] = "[x] " + tareas[paraMarcar];
                    break;
                case 4:
                    MostrarTareas(tareas);
                    break;
            }
        } while (opcion != 0);
    }

    private static bool ElegirTarea(List<string> tareas, out int indice)
    {
        MostrarTareas(tareas);
        indice = -1;
        if (tareas.Count == 0)
            return false;

        indice = Entrada.Entero("Número de la tarea (0 para cancelar): ", 0, tareas.Count) - 1;
        return indice >= 0;
    }

    private static void MostrarTareas(List<string> tareas)
    {
        if (tareas.Count == 0)
            Console.WriteLine("Aún no hay tareas.");

        for (int i = 0; i < tareas.Count; i++)
            Console.WriteLine($"{i + 1}. {tareas[i]}");
    }
}
