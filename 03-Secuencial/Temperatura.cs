// Alexander Vargas | TDS-002 | Conversor de temperatura.
using Comun;

internal static partial class Program
{
    private static void Temperatura()
    {
        double celsius = Entrada.Real("Grados Celsius: ", -273.15);
        double fahrenheit = celsius * 9 / 5 + 32;
        double kelvin = celsius + 273.15;
        Console.WriteLine($"Fahrenheit: {fahrenheit:F2} °F");
        Console.WriteLine($"Kelvin: {kelvin:F2} K");
    }
}
