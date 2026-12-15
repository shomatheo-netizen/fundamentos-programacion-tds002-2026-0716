// Alexander Vargas | TDS-002 | Adivina el número.
using Comun;

internal static partial class Program
{
    private static void Adivinar()
    {
        string repetir;
        do
        {
            int secreto = Random.Shared.Next(1, 101);
            int intentos = 0;
            int numero = 0;

            while (numero != secreto)
            {
                numero = Entrada.Entero("Número entre 1 y 100: ", 1, 100);
                intentos++;
                if (numero < secreto)
                    Console.WriteLine("El número secreto es mayor.");
                else if (numero > secreto)
                    Console.WriteLine("El número secreto es menor.");
            }

            Console.WriteLine($"¡Acertaste! Intentos: {intentos}");
            do
            {
                repetir = Entrada.Texto("¿Volver a jugar? (s/n): ").ToLowerInvariant();
            } while (repetir != "s" && repetir != "n");
        } while (repetir == "s");
    }
}
