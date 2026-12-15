// Alexander Vargas | TDS-002 | Entradas y salidas de existencias.
using Comun;

internal static partial class Program
{
    private static void MoverExistencias(bool esEntrada)
    {
        Producto? producto = BuscarPorCodigo(LeerCodigo());
        if (producto is null)
        {
            Console.WriteLine("No se encontró el producto.");
            return;
        }

        int cantidad = Entrada.Entero("Cantidad de unidades: ", 1, LimiteExistencias);
        if (!esEntrada && cantidad > producto.Existencias)
        {
            Console.WriteLine($"Existencias insuficientes. Disponibles: {producto.Existencias}.");
            return;
        }

        if (esEntrada && cantidad > LimiteExistencias - producto.Existencias)
        {
            Console.WriteLine($"El producto admite hasta {LimiteExistencias} unidades.");
            return;
        }

        producto.Existencias += esEntrada ? cantidad : -cantidad;
        string movimiento = esEntrada ? "Entrada" : "Salida";
        Console.WriteLine($"{movimiento} registrada. Existencias de {producto.Nombre}: {producto.Existencias}.");
    }
}
