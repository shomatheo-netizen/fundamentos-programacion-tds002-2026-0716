// Alexander Vargas | TDS-002 | Juego del ahorcado.
using Comun;

internal static class Ahorcado
{
    public static void Ejecutar()
    {
        string[] palabras = ["teclado", "consola", "pantalla", "ventana", "programa"];
        string secreta = palabras[Random.Shared.Next(palabras.Length)];
        char[] visible = new char[secreta.Length];
        Array.Fill(visible, '-');
        List<char> intentadas = new();
        int vidas = 6;

        while (vidas > 0 && Array.IndexOf(visible, '-') >= 0)
        {
            Console.WriteLine($"Palabra: {string.Join(' ', visible)} | Vidas: {vidas}");
            string entrada = Entrada.Texto("Letra: ").ToLowerInvariant();
            if (!char.TryParse(entrada, out char letra) || !char.IsLetter(letra))
            {
                Console.WriteLine("Escribe una sola letra.");
                continue;
            }
            if (intentadas.Contains(letra))
            {
                Console.WriteLine("Ya probaste esa letra.");
                continue;
            }

            intentadas.Add(letra);
            if (!RevelarLetra(secreta, visible, letra))
                vidas--;
        }

        Console.WriteLine(vidas > 0 ? $"¡Ganaste! La palabra era {secreta}." : $"Perdiste. La palabra era {secreta}.");
    }

    private static bool RevelarLetra(string secreta, char[] visible, char letra)
    {
        bool encontrada = false;
        for (int i = 0; i < secreta.Length; i++)
        {
            if (secreta[i] == letra)
            {
                visible[i] = letra;
                encontrada = true;
            }
        }
        return encontrada;
    }
}
