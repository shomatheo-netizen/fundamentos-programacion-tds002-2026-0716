// Alexander Vargas | TDS-002 | Nómina simple.
using Comun;

internal static partial class Program
{
    private static void Nomina()
    {
        const decimal TasaAfp = 0.0287m;
        const decimal TasaSfs = 0.0304m;
        decimal horas = Entrada.Dinero("Horas trabajadas: ");
        decimal tarifa = Entrada.Dinero("Tarifa por hora (RD$): ");
        decimal bruto = horas * tarifa;
        decimal afp = bruto * TasaAfp;
        decimal sfs = bruto * TasaSfs;
        decimal neto = bruto - afp - sfs;

        Console.WriteLine($"Salario bruto: RD$ {bruto:F2}");
        Console.WriteLine($"Descuento AFP (2.87 %): RD$ {afp:F2}");
        Console.WriteLine($"Descuento SFS (3.04 %): RD$ {sfs:F2}");
        Console.WriteLine($"Salario neto: RD$ {neto:F2}");
    }
}
