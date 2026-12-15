// Alexander Vargas | TDS-002 | Calculadora de viaje.
using Comun;

internal static class Program
{
    private static void Main() => Entrada.Ejecutar(CalcularViaje);

    private static void CalcularViaje()
    {
        double distancia = Entrada.Real("Distancia en km: ", 0, 1e9);
        double consumo = Entrada.Real("Rendimiento en km por galón: ", 0.001, 1e9);
        decimal precio = Entrada.Dinero("Precio del galón (RD$): ");
        int pasajeros = Entrada.Entero("Cantidad de pasajeros: ", 1);

        double galones = distancia / consumo;
        decimal costo = (decimal)galones * precio;
        Console.WriteLine($"Combustible necesario: {galones:F2} galones");
        Console.WriteLine($"Costo total: RD$ {costo:F2}");
        Console.WriteLine($"Costo por pasajero: RD$ {costo / pasajeros:F2}");
    }
}
