using System;
using static Practica_1.DIP;
using static Practica_1.ISP;
using static Practica_1.LSP;
using static Practica_1.OCP;
using static Practica_1.SRP;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Pruebas SOLID ===\n");

        ProbarSRP();
        ProbarOCP();
        ProbarLSP();
        ProbarISP();
        ProbarDIP();

        Console.WriteLine("\n=== Fin de las pruebas ===");
    }

    // SRP
    static void ProbarSRP()
    {
        Console.WriteLine("SRP:");

        var pedido = new Pedido();
        var envio = new EnvioPedido();
        var factura = new Factura();

        pedido.CrearPedido("Lisander", "Nutella");
        envio.Envio("Lisander", "Calle Cacaos");
        factura.ImprimirFactura("Lisander", "Nutella");

        Console.WriteLine();
    }

    // OCP
    static void ProbarOCP()
    {
        Console.WriteLine("OCP:");

        var calculadora = new CalculadoraDeDescuentos();

        var regular = new ClienteRegular();
        var vip = new ClienteVIP();

        Console.WriteLine("Regular: " + calculadora.Calcular(regular, 100));
        Console.WriteLine("VIP: " + calculadora.Calcular(vip, 100));

        Console.WriteLine();
    }

    // LSP
    static void ProbarLSP()
    {
        Console.WriteLine("LSP:");

        Vehiculo coche = new Coche();
        Vehiculo moto = new Bicicleta();

        coche.Encender();
        moto.Encender();

        IVehiculoConMaletero cocheConMaletero = new Coche();
        cocheConMaletero.AbrirMaletero();

        Console.WriteLine();
    }

    // ISP
    static void ProbarISP()
    {
        Console.WriteLine("ISP:");

        Humano humano = new Humano();
        Robot robot = new Robot();

        humano.Trabajar();
        humano.Comer();
        humano.Descansar();

        robot.Trabajar();

        Console.WriteLine();
    }

    // DIP
    static void ProbarDIP()
    {
        Console.WriteLine("DIP:");

        IServicioCorreo smtp = new SmtpCliente();
        EnvioDeCorreo envio = new EnvioDeCorreo(smtp);

        envio.EnviarCorreo("victor@email.com", "Hola desde SMTP");

        Console.WriteLine();

        IServicioCorreo api = new ServicioCorreoApi();
        EnvioDeCorreo envioApi = new EnvioDeCorreo(api);

        envioApi.EnviarCorreo("victor@email.com", "Hola desde API");

        Console.WriteLine();
    }
}
