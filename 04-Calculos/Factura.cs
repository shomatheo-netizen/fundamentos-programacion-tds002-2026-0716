// Alexander Vargas | TDS-002 | Factura de colmado.
using Comun;

internal static partial class Program
{
    private static void Factura()
    {
        const decimal TasaItbis = 0.18m;
        string cliente = Entrada.Texto("Nombre del cliente: ");
        var primero = LeerProducto(1);
        var segundo = LeerProducto(2);
        var tercero = LeerProducto(3);
        decimal subtotal = primero.Importe + segundo.Importe + tercero.Importe;
        decimal itbis = subtotal * TasaItbis;

        Console.WriteLine($"\nFactura de {cliente} (RD$)");
        Console.WriteLine($"{"Producto",-24} {"Cant.",6} {"Precio",14} {"Importe",17}");
        ImprimirProducto(primero);
        ImprimirProducto(segundo);
        ImprimirProducto(tercero);
        Console.WriteLine($"{"Subtotal",-24}{subtotal,40:F2}");
        Console.WriteLine($"{"ITBIS (18 %)",-24}{itbis,40:F2}");
        Console.WriteLine($"{"Total",-24}{subtotal + itbis,40:F2}");
    }

    private static (string Nombre, int Cantidad, decimal Precio, decimal Importe) LeerProducto(int numero)
    {
        string nombre = Entrada.Texto($"Producto {numero}: ");
        decimal precio = Entrada.Dinero("Precio unitario: ");
        int cantidad = Entrada.Entero("Cantidad: ", 1);
        return (nombre, cantidad, precio, cantidad * precio);
    }

    private static void ImprimirProducto((string Nombre, int Cantidad, decimal Precio, decimal Importe) producto)
    {
        string nombre = producto.Nombre.Length <= 24 ? producto.Nombre : producto.Nombre[..21] + "...";
        Console.WriteLine($"{nombre,-24} {producto.Cantidad,6} {producto.Precio,14:F2} {producto.Importe,17:F2}");
    }
}
