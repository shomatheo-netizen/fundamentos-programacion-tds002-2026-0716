// Alexander Vargas | TDS-002 | Resumen y alerta por pocas existencias.
using Comun;

internal static partial class Program
{
    private const int UmbralBajo = 5;

    private static void MostrarResumen()
    {
        long[] unidadesPorCategoria = new long[Categorias.Length];
        decimal valor = 0m;
        long unidades = 0;
        int productosBajos = 0;

        foreach (Producto producto in Productos)
        {
            unidadesPorCategoria[producto.Categoria] += producto.Existencias;
            unidades += producto.Existencias;
            valor += producto.Precio * producto.Existencias;
            if (producto.Existencias <= UmbralBajo)
                productosBajos++;
        }

        Console.WriteLine($"Productos distintos: {Productos.Count}");
        Console.WriteLine($"Unidades en total: {unidades}");
        Console.WriteLine($"Valor estimado: RD$ {valor:F2}");
        Console.WriteLine("Unidades por categoría:");
        for (int i = 0; i < Categorias.Length; i++)
            Console.WriteLine($"  {Categorias[i]}: {unidadesPorCategoria[i]}");

        Console.WriteLine($"Productos con {UmbralBajo} unidades o menos: {productosBajos}");
        foreach (Producto producto in Productos)
        {
            if (producto.Existencias <= UmbralBajo)
                Console.WriteLine($"  {producto.Codigo} - {producto.Nombre}: {producto.Existencias}");
        }
    }
}
