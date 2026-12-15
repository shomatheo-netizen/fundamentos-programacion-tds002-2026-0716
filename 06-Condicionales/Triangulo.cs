// Alexander Vargas | TDS-002 | Clasificar triángulo.
using Comun;

internal static partial class Program
{
    private static void Triangulo()
    {
        double a = Entrada.Real("Primer lado: ", 0, 1e100);
        double b = Entrada.Real("Segundo lado: ", 0, 1e100);
        double c = Entrada.Real("Tercer lado: ", 0, 1e100);

        if (a <= 0 || b <= 0 || c <= 0 || a + b <= c || a + c <= b || b + c <= a)
            Console.WriteLine("Los lados no forman un triángulo.");
        else if (a == b && b == c)
            Console.WriteLine("Triángulo equilátero.");
        else if (a == b || a == c || b == c)
            Console.WriteLine("Triángulo isósceles.");
        else
            Console.WriteLine("Triángulo escaleno.");
    }
}
