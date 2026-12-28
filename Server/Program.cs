namespace Server;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== SERVER ===");
        Console.WriteLine("Izaberite protokol:");
        Console.WriteLine("1. TCP");
        Console.WriteLine("2. UDP");
        Console.Write("Izbor: ");
        string? izbor = Console.ReadLine();

        // TODO (Zadatak 2): Učitaj port (npr. podrazumevano 5050),
        // ispiši IP adresu i port na kom server sluša, i pokreni TcpServerHandler ili UdpServerHandler.
        // TODO (Zadatak 8): Na kraju rada servera pozovi performanceTracker.IspisiIzvestaj().

        var performanceTracker = new PerformanceTracker();

        if (izbor == "1")
        {
            var tcpServer = new TcpServerHandler(5050, performanceTracker);
            tcpServer.Pokreni();
        }
        else if (izbor == "2")
        {
            var udpServer = new UdpServerHandler(5050, performanceTracker);
            udpServer.Pokreni();
        }
        else
        {
            Console.WriteLine("Nepoznat izbor.");
        }
    }
}
