// Alexander Vargas | TDS-002 | Área y perímetro.
using Comun;

internal static partial class Program
{
    private static void Geometria()
    {
        double radio = Entrada.Real("Radio del círculo: ", 0.000001, 1e100);
        double baseRectangulo = Entrada.Real("Base del rectángulo: ", 0.000001, 1e100);
        double altura = Entrada.Real("Altura del rectángulo: ", 0.000001, 1e100);

        double areaCirculo = Math.PI * Math.Pow(radio, 2);
        double perimetroCirculo = 2 * Math.PI * radio;
        double areaRectangulo = baseRectangulo * altura;
        double perimetroRectangulo = 2 * (baseRectangulo + altura);

        Console.WriteLine($"Círculo | Área: {areaCirculo:F2} | Perímetro: {perimetroCirculo:F2}");
        Console.WriteLine($"Rectángulo | Área: {areaRectangulo:F2} | Perímetro: {perimetroRectangulo:F2}");
    }
}
