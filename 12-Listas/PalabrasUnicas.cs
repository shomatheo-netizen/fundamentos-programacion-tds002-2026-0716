// Alexander Vargas | TDS-002 | Palabras sin repetidos.
using Comun;

internal static partial class Program
{
    private static void PalabrasUnicas()
    {
        List<string> palabras = new();

        while (true)
        {
            string palabra = Entrada.Texto("Palabra (fin para terminar): ").ToLowerInvariant();
            if (palabra == "fin")
                break;
            if (!palabras.Contains(palabra))
                palabras.Add(palabra);
        }

        palabras.Sort(StringComparer.Create(new System.Globalization.CultureInfo("es-DO"), false));
        Console.WriteLine($"Palabras ordenadas: {string.Join(", ", palabras)}");
    }
}
