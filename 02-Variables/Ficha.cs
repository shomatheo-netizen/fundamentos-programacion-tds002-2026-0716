// Alexander Vargas | TDS-002 | Ficha de datos.
using Comun;

internal static partial class Program
{
    private static void Ficha()
    {
        string nombre = Entrada.Texto("Nombre: ");
        int edad = Entrada.Entero("Edad en años: ", 0, 130);
        double estatura = Entrada.Real("Estatura en metros: ", 0.1, 3);
        float peso = (float)Entrada.Real("Peso en kilogramos: ", 0.1, 700);

        char inicial;
        while (!char.TryParse(Entrada.Texto("Inicial del apellido: "), out inicial) || !char.IsLetter(inicial))
            Console.WriteLine("Escribe una sola letra.");

        bool activo;
        while (!bool.TryParse(Entrada.Texto("¿Es estudiante activo? (true/false): "), out activo))
            Console.WriteLine("Escribe true o false.");

        Console.WriteLine($"{nombre} {char.ToUpperInvariant(inicial)}. | {edad} años | {estatura:F2} m | {peso:F1} kg | Estudiante activo: {activo}");
    }
}
