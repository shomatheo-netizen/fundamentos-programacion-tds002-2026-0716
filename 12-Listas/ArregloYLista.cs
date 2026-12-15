// Alexander Vargas | TDS-002 | Nombres en un arreglo y en una lista.
using Comun;

internal static partial class Program
{
    private static void ArregloYLista()
    {
        Console.WriteLine("1. Usar arreglo | 2. Usar lista");
        int opcion = Entrada.Entero("Estructura: ", 1, 2);
        int cantidad = Entrada.Entero("Cantidad de nombres: ", 0, 100);

        if (opcion == 1)
            ConArreglo(cantidad);
        else
            ConLista(cantidad);
    }

    private static void ConArreglo(int cantidad)
    {
        // El arreglo se crea con longitud fija y se llenan sus posiciones.
        string[] nombres = new string[cantidad];
        for (int i = 0; i < nombres.Length; i++)
            nombres[i] = Entrada.Texto($"Nombre {i + 1}: ");

        foreach (string nombre in nombres)
            Console.WriteLine(nombre);
    }

    private static void ConLista(int cantidad)
    {
        // Add agrega elementos y List<T> amplía su capacidad cuando hace falta.
        List<string> nombres = new();
        for (int i = 0; i < cantidad; i++)
            nombres.Add(Entrada.Texto($"Nombre {i + 1}: "));

        foreach (string nombre in nombres)
            Console.WriteLine(nombre);
    }
}
