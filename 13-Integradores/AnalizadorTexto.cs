// Alexander Vargas | TDS-002 | Análisis de una frase.
using System.Text;
using Comun;

internal static class AnalizadorTexto
{
    public static void Ejecutar()
    {
        string frase = Entrada.Texto("Frase: ");
        List<string> palabras = ExtraerPalabras(frase);
        var conteo = ContarLetras(frase);
        string larga = PalabraMasLarga(palabras);

        Console.WriteLine($"Palabras: {palabras.Count}");
        Console.WriteLine($"Vocales: {conteo.Vocales}");
        Console.WriteLine($"Consonantes: {conteo.Consonantes}");
        Console.WriteLine(larga.Length == 0 ? "No se encontraron palabras." : $"Palabra más larga: {larga}");
    }

    private static List<string> ExtraerPalabras(string frase)
    {
        List<string> palabras = new();
        StringBuilder actual = new();
        foreach (char caracter in frase)
        {
            if (char.IsLetter(caracter))
                actual.Append(caracter);
            else if (actual.Length > 0)
            {
                palabras.Add(actual.ToString());
                actual.Clear();
            }
        }

        if (actual.Length > 0)
            palabras.Add(actual.ToString());
        return palabras;
    }

    private static (int Vocales, int Consonantes) ContarLetras(string frase)
    {
        const string Vocales = "aeiouáéíóúü";
        int vocales = 0;
        int consonantes = 0;
        foreach (char letra in frase.Normalize().ToLowerInvariant())
        {
            if (Vocales.Contains(letra))
                vocales++;
            else if (char.IsLetter(letra))
                consonantes++;
        }
        return (vocales, consonantes);
    }

    private static string PalabraMasLarga(List<string> palabras)
    {
        string mayor = "";
        foreach (string palabra in palabras)
        {
            if (palabra.Length > mayor.Length)
                mayor = palabra;
        }
        return mayor;
    }
}
