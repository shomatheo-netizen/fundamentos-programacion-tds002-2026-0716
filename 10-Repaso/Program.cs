// Alexander Vargas | TDS-002 | Simulación de un cajero automático.
using Comun;

internal static class Program
{
    private const string PinDemostracion = "1234";

    private static void Main() => Entrada.Ejecutar(Iniciar);

    private static void Iniciar()
    {
        if (!ValidarPin())
            return;

        decimal saldo = 10_000m;
        int opcion;
        do
        {
            MostrarMenu();
            opcion = Entrada.Entero("Opción: ", 0, 3);
            switch (opcion)
            {
                case 1: MostrarSaldo(saldo); break;
                case 2: saldo = Depositar(saldo); break;
                case 3: saldo = Retirar(saldo); break;
            }
        } while (opcion != 0);
    }

    private static bool ValidarPin()
    {
        for (int intento = 1; intento <= 3; intento++)
        {
            if (Entrada.Texto("PIN de prueba (4 dígitos): ") == PinDemostracion)
                return true;

            Console.WriteLine($"PIN incorrecto. Intentos restantes: {3 - intento}.");
        }
        Console.WriteLine("Acceso bloqueado.");
        return false;
    }

    private static void MostrarMenu()
    {
        Console.WriteLine("\n1. Consultar saldo\n2. Depositar\n3. Retirar\n0. Salir");
    }

    private static void MostrarSaldo(decimal saldo) => Console.WriteLine($"Saldo: RD$ {saldo:F2}");

    private static decimal Depositar(decimal saldo)
    {
        decimal monto = Entrada.Dinero("Monto a depositar: ", 0.01m);
        saldo += monto;
        MostrarSaldo(saldo);
        return saldo;
    }

    private static decimal Retirar(decimal saldo)
    {
        decimal monto = Entrada.Dinero("Monto a retirar: ", 0.01m);
        if (monto % 100m != 0)
            Console.WriteLine("El monto debe ser múltiplo de RD$ 100.");
        else if (monto > saldo)
            Console.WriteLine("Fondos insuficientes.");
        else
        {
            saldo -= monto;
            MostrarSaldo(saldo);
        }
        return saldo;
    }
}
