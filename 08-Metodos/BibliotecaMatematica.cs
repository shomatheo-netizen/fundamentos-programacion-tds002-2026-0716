// Alexander Vargas | TDS-002 | Biblioteca matemática.
using Comun;

internal static partial class Program
{
    private static void ProbarFactorial()
    {
        int numero = Entrada.Entero("Número de 0 a 20: ", 0, 20);
        Console.WriteLine($"Factorial: {Factorial(numero)}");
    }

    private static void ProbarPrimo()
    {
        int numero = Entrada.Entero("Número entero: ");
        Console.WriteLine(EsPrimo(numero) ? "Es primo." : "No es primo.");
    }

    private static void ProbarMcd()
    {
        int primero = Entrada.Entero("Primer entero: ");
        int segundo = Entrada.Entero("Segundo entero: ");
        Console.WriteLine($"MCD: {Mcd(primero, segundo)}");
    }

    private static void ProbarPotencia()
    {
        double numero = Entrada.Real("Base: ");
        int exponente = Entrada.Entero("Exponente entero: ");
        if (numero == 0 && exponente < 0)
        {
            Console.WriteLine("Cero no admite exponentes negativos.");
            return;
        }
        Console.WriteLine($"Potencia: {Potencia(numero, exponente)}");
    }

    private static long Factorial(int numero)
    {
        long resultado = 1;
        for (int factor = 2; factor <= numero; factor++)
            resultado *= factor;
        return resultado;
    }

    private static bool EsPrimo(int numero)
    {
        if (numero < 2)
            return false;

        for (int divisor = 2; divisor <= numero / divisor; divisor++)
        {
            if (numero % divisor == 0)
                return false;
        }
        return true;
    }

    private static long Mcd(int primero, int segundo)
    {
        long a = Math.Abs((long)primero);
        long b = Math.Abs((long)segundo);
        while (b != 0)
        {
            long residuo = a % b;
            a = b;
            b = residuo;
        }
        return a;
    }

    private static double Potencia(double numero, int exponente)
    {
        long pendiente = Math.Abs((long)exponente);
        double factor = exponente < 0 ? 1 / numero : numero;
        double resultado = 1;

        // Se duplica la potencia del factor en cada vuelta.
        while (pendiente > 0)
        {
            if (pendiente % 2 == 1)
                resultado *= factor;
            factor *= factor;
            pendiente /= 2;
        }
        return resultado;
    }
}
