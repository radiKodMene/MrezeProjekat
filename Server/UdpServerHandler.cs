using System.Net;
using System.Net.Sockets;
using Common.Models;

namespace Server;

/// <summary>
/// [Zadaci 2, 3, 6, 7] Neblokirajući UDP server sa Socket.Select multipleksiranjem za više klijenata.
/// </summary>
public class UdpServerHandler
{
    private readonly int _port;
    private readonly PerformanceTracker _performanceTracker;
    private readonly Dictionary<string, NacinKomunikacije> _klijentiPoAdresi = new();

    public UdpServerHandler(int port, PerformanceTracker performanceTracker)
    {
        _port = port;
        _performanceTracker = performanceTracker;
    }

    public void Pokreni()
    {
        // TODO (Zadatak 2): Kreiraj UDP Socket, Bind na IPAddress.Any i _port, Blocking = false.
        // TODO (Zadatak 5): Generiši serverski RSA par ključeva za RSA klijente.
        // TODO (Zadatak 7): Glavna while petlja sa Socket.Select(checkRead, null, checkError, 1_000_000):
        //   - ReceiveFrom(buffer, ref remoteEndPoint)
        //   - Ključ u _klijentiPoAdresi je remoteEndPoint.ToString()
        //   - Handshake -> prepoznaj algoritam preko SHA-256, sačuvaj NacinKomunikacije, pošalji HandshakeOk (SendTo)
        //   - Poruka -> izmeri dekripciju Stopwatch-om, zabeleži u _performanceTracker,
        //     automatski šifruj i pošalji Odgovor nazad na remoteEndPoint (SendTo).
        //   - Proveri Console.KeyAvailable (npr. taster 'Q') za uredno gašenje i ispis performansi.
        Console.WriteLine($"[TODO] UDP server na portu {_port} još nije implementiran.");
    }
}
