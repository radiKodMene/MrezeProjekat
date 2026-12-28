using System.Net;
using System.Net.Sockets;
using Common.Models;

namespace Server;

/// <summary>
/// [Zadaci 2, 3, 6, 7] Neblokirajući TCP server sa Socket.Select multipleksiranjem za više klijenata.
/// </summary>
public class TcpServerHandler
{
    private readonly int _port;
    private readonly PerformanceTracker _performanceTracker;
    private readonly Dictionary<Socket, NacinKomunikacije> _klijenti = new();

    public TcpServerHandler(int port, PerformanceTracker performanceTracker)
    {
        _port = port;
        _performanceTracker = performanceTracker;
    }

    public void Pokreni()
    {
        // TODO (Zadatak 2): Kreiraj TCP Socket, Bind na IPAddress.Any i _port, Listen(10), Blocking = false.
        // TODO (Zadatak 5): Generiši serverski RSA par ključeva za RSA klijente.
        // TODO (Zadatak 7): Glavna while petlja sa Socket.Select(checkRead, null, checkError, 1_000_000):
        //   - Ako je listenSocket spreman: Accept(), noviKlijent.Blocking = false, dodaj u _klijenti.
        //   - Ako je klijentski socket spreman: primi MreznaPoruka (Handshake -> prepoznaj SHA hash,
        //     sačuvaj NacinKomunikacije, pošalji HandshakeOk; Poruka -> izmeri dekripciju Stopwatch-om,
        //     zabeleži u _performanceTracker, automatski šifruj i pošalji Odgovor).
        //   - Proveri Console.KeyAvailable (npr. taster 'Q') za uredno gašenje i ispis performansi.
        Console.WriteLine($"[TODO] TCP server na portu {_port} još nije implementiran.");
    }
}
