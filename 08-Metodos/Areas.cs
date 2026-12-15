// Alexander Vargas | TDS-002 | Sobrecarga de áreas.
using Comun;

internal static partial class Program
{
    private static void Areas()
    {
        Console.WriteLine("1. Cuadrado | 2. Rectángulo | 3. Triángulo");
        int figura = Entrada.Entero("Figura: ", 1, 3);
        double a = Entrada.Real("Primer lado: ", 0.000001, 1e75);
        if (figura == 1)
        {
            Console.WriteLine($"Área del cuadrado: {Area(a):F2}");
            return;
        }

        double b = Entrada.Real("Segundo lado: ", 0.000001, 1e75);
        if (figura == 2)
        {
            Console.WriteLine($"Área del rectángulo: {Area(a, b):F2}");
            return;
        }

        double c = Entrada.Real("Tercer lado: ", 0.000001, 1e75);
        if (a + b <= c || a + c <= b || b + c <= a)
        {
            Console.WriteLine("Los lados no forman un triángulo.");
            return;
        }

        Console.WriteLine($"Área del triángulo: {Area(a, b, c):F2}");
    }

    private static double Area(double lado) => lado * lado;

    private static double Area(double b, double h) => b * h;

    private static double Area(double a, double b, double c)
    {
        double semiperimetro = (a + b + c) / 2;
        return Math.Sqrt(semiperimetro * (semiperimetro - a) * (semiperimetro - b) * (semiperimetro - c));
    }
}
