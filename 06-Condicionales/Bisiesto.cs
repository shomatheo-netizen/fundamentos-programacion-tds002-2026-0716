// Alexander Vargas | TDS-002 | Año bisiesto.
using Comun;

internal static partial class Program
{
    private static void Bisiesto()
    {
        int anio = Entrada.Entero("Año: ", 1);
        bool bisiesto = (anio % 4 == 0 && anio % 100 != 0) || anio % 400 == 0;
        Console.WriteLine(bisiesto ? "Es bisiesto." : "No es bisiesto.");
    }
}
