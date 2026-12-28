using Common;

namespace Client;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("========== KLIJENT ==========");
        Console.WriteLine("Izaberite protokol:");
        Console.WriteLine("1. TCP");
        Console.WriteLine("2. UDP");
        Console.Write("Izbor protokola: ");
        string? protokol = Console.ReadLine();

        Console.WriteLine("Izaberite algoritam šifrovanja:");
        Console.WriteLine("1. DES");
        Console.WriteLine("2. RSA");
        Console.WriteLine("3. AES");
        Console.WriteLine("4. TripleDES");
        Console.Write("Izbor algoritma: ");
        string? algoritamIzbor = Console.ReadLine();

        Algoritmi algoritam;

        switch (algoritamIzbor)
        {
            case "1":
                algoritam = Algoritmi.DES;
                break;
            case "2":
                algoritam = Algoritmi.RSA;
                break;
            case "3":
                algoritam = Algoritmi.AES;
                break;
            case "4":
                algoritam = Algoritmi.TripleDES;
                break;
                    
            default:
                algoritam = Algoritmi.DES;
            break;
        }


        // TODO (Zadatak 2): Omogući unos IP adrese i porta servera (podrazumevano 127.0.0.1:5050).

        string serverIp = "127.0.0.1";
        int serverPort = 5050;

        System.Console.WriteLine("Da li zelite unos IP adrese i porta? (da/ne) Podrazumevana vrednost je 127.0.0.1:5050");

        string? provera = Console.ReadLine();

        if(provera == "da" || provera == "Da" || provera == "DA")
        {
            Console.Write("IP adresa: ");
            string? unosIp = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(unosIp)) serverIp = unosIp;

            Console.Write("Port: ");
            int unosPort;
            if (int.TryParse(Console.ReadLine(), out unosPort)) serverPort = unosPort;
        }

        if (protokol == "1")
        {
            var tcpKlijent = new TcpClientHandler(serverIp ?? "127.0.0.1", serverPort, algoritam);
            tcpKlijent.Pokreni();
        }
        else if (protokol == "2")
        {
            var udpKlijent = new UdpClientHandler(serverIp ?? "127.0.0.1", serverPort, algoritam);
            udpKlijent.Pokreni();
        }
        else
        {
            Console.WriteLine("Nepoznat izbor protokola.");
        }
    }
}
