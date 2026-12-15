// Alexander Vargas | TDS-002 | Saludo personalizado.
using Comun;

internal static partial class Program
{
    private static void Saludo()
    {
        string nombre = Entrada.Texto("Nombre: ");
        string apellido = Entrada.Texto("Apellido: ");
        string completo = $"{nombre} {apellido}";
        string letras = new string(completo.Where(char.IsLetter).ToArray());
        string iniciales = nombre.Substring(0, 1) + apellido.Substring(0, 1);

        Console.WriteLine($"Hola, {completo.ToUpper()}.");
        Console.WriteLine($"Cantidad de letras: {letras.Length}");
        Console.WriteLine($"Iniciales: {iniciales.ToUpper()}");
    }
}
