// Alexander Vargas | TDS-002 | Lectura de datos en la consola.
using System.Globalization;

namespace Comun;

internal static class Entrada
{
    public static void Ejecutar(Action accion)
    {
        try
        {
            accion();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
        }
    }

    private static string Leer(string mensaje)
    {
        Console.Write(mensaje);
        return (Console.ReadLine() ?? throw new EndOfStreamException()).Trim();
    }

    public static string Texto(string mensaje)
    {
        while (true)
        {
            string texto = Leer(mensaje);
            if (texto.Length > 0)
                return texto;
            Console.WriteLine("Escribe un valor.");
        }
    }

    public static int Entero(string mensaje, int minimo = int.MinValue, int maximo = int.MaxValue)
    {
        while (true)
        {
            if (int.TryParse(Leer(mensaje), out int numero) && numero >= minimo && numero <= maximo)
                return numero;
            Console.WriteLine($"Escribe un entero entre {minimo} y {maximo}.");
        }
    }

    public static double Real(string mensaje, double minimo = double.MinValue, double maximo = double.MaxValue)
    {
        while (true)
        {
            string texto = Leer(mensaje).Replace(',', '.');
            if (double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double numero)
                && double.IsFinite(numero) && numero >= minimo && numero <= maximo)
                return numero;
            Console.WriteLine("Escribe un número válido para el rango indicado.");
        }
    }

    public static decimal Dinero(string mensaje, decimal minimo = 0m, decimal maximo = 1_000_000_000m)
    {
        while (true)
        {
            string texto = Leer(mensaje).Replace(',', '.');
            if (decimal.TryParse(texto, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out decimal numero) && numero >= minimo && numero <= maximo)
                return numero;
            Console.WriteLine("Escribe un importe válido.");
        }
    }
}
