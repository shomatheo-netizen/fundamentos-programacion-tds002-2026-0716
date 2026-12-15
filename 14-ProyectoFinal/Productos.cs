// Alexander Vargas | TDS-002 | Registro y búsqueda interna de productos.
using Comun;

internal static partial class Program
{
    private const int LimiteExistencias = 1_000_000;
    private static readonly string[] Categorias = ["Alimentos", "Bebidas", "Limpieza", "Otros"];
    private static readonly List<Producto> Productos = new();

    private sealed class Producto
    {
        public required string Codigo { get; init; }
        public required string Nombre { get; init; }
        public required int Categoria { get; init; }
        public required decimal Precio { get; init; }
        public int Existencias { get; set; }
    }

    private static void Registrar()
    {
        string codigo = LeerCodigo();
        if (BuscarPorCodigo(codigo) is not null)
        {
            Console.WriteLine("Ese código ya está registrado.");
            return;
        }

        string nombre;
        do
        {
            nombre = Entrada.Texto("Nombre del producto (máximo 40 caracteres): ");
            if (nombre.Length > 40)
                Console.WriteLine("Escribe un nombre más corto.");
        } while (nombre.Length > 40);

        for (int i = 0; i < Categorias.Length; i++)
            Console.WriteLine($"{i + 1}. {Categorias[i]}");

        int categoria = Entrada.Entero("Categoría: ", 1, Categorias.Length) - 1;
        decimal precio = Entrada.Dinero("Precio unitario en RD$: ", 0.01m);
        int existencias = Entrada.Entero("Existencias iniciales: ", 0, LimiteExistencias);

        Productos.Add(new Producto
        {
            Codigo = codigo,
            Nombre = nombre,
            Categoria = categoria,
            Precio = precio,
            Existencias = existencias
        });
        Console.WriteLine($"Producto registrado: {nombre} ({codigo}).");
    }

    private static string LeerCodigo()
    {
        while (true)
        {
            string codigo = Entrada.Texto("Código del producto: ").ToUpperInvariant();
            if (codigo.Length <= 12 && codigo.All(c => char.IsAsciiLetterOrDigit(c) || c == '-'))
                return codigo;
            Console.WriteLine("Usa hasta 12 caracteres, con letras de A a Z, dígitos o guiones.");
        }
    }

    private static Producto? BuscarPorCodigo(string codigo)
    {
        int indice = 0;
        while (indice < Productos.Count)
        {
            if (Productos[indice].Codigo == codigo)
                return Productos[indice];
            indice++;
        }
        return null;
    }
}
