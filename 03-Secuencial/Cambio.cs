// Alexander Vargas | TDS-002 | Cambio de moneda.
using Comun;

internal static partial class Program
{
    private static void Cambio()
    {
        decimal pesos = Entrada.Dinero("Monto en pesos dominicanos: ");
        decimal tasaDolar = Entrada.Dinero("Pesos por 1 dólar: ", 0.01m);
        decimal tasaEuro = Entrada.Dinero("Pesos por 1 euro: ", 0.01m);
        Console.WriteLine($"Equivalente en dólares: US$ {pesos / tasaDolar:F2}");
        Console.WriteLine($"Equivalente en euros: EUR {pesos / tasaEuro:F2}");
    }
}
