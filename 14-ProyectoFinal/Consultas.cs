// Alexander Vargas | TDS-002 | Consultas de inventario.
using Comun;

internal static partial class Program
{
    private static void Listar()
    {
        if (Productos.Count == 0)
        {
            Console.WriteLine("El inventario está vacío.");
            return;
        }

        ImprimirEncabezado();
        foreach (Producto producto in Productos)
            ImprimirProducto(producto);
    }

    private static void Buscar()
    {
        Producto? producto = BuscarPorCodigo(LeerCodigo());
        if (producto is null)
        {
            Console.WriteLine("No se encontró el producto.");
            return;
        }

        ImprimirEncabezado();
        ImprimirProducto(producto);
    }

    private static void ImprimirEncabezado()
    {
        Console.WriteLine();
        Console.WriteLine($"{"Código",-12} {"Producto",-24} {"Categoría",-10} {"Precio RD$",13} {"Unidades",9}");
        Console.WriteLine(new string('-', 72));
    }

    private static void ImprimirProducto(Producto producto)
    {
        string nombre = producto.Nombre.Length <= 24 ? producto.Nombre : producto.Nombre[..21] + "...";
        Console.WriteLine($"{producto.Codigo,-12} {nombre,-24} {Categorias[producto.Categoria],-10} {producto.Precio,13:F2} {producto.Existencias,9}");
    }
}
