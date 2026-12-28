using System.Net;
using System.Net.Sockets;
using Common;

namespace Client;

/// <summary>
/// [Zadaci 2, 3, 6] UDP klijent: SHA handshake, slanje šifrovanih datagrama i dekripcija odgovora.
/// </summary>
public class UdpClientHandler
{
    private readonly string _serverIp;
    private readonly int _serverPort;
    private readonly Algoritmi _algoritam;

    public UdpClientHandler(string serverIp, int serverPort, Algoritmi algoritam)
    {
        _serverIp = serverIp;
        _serverPort = serverPort;
        _algoritam = algoritam;
    }

    public void Pokreni()
    {
        // TODO (Zadatak 2): Kreiraj UDP Socket i IPEndPoint za (_serverIp, _serverPort).
        // TODO (Zadatak 3): Generiši ključ (+ IV ili RSA par), izračunaj SHA-256 heš naziva algoritma,
        // pošalji Handshake preko SendTo i sačekaj HandshakeOk preko ReceiveFrom.
        // TODO (Zadatak 6): U petlji učitavaj poruke, šifruj, šalji preko SendTo,
        // primi šifrovan Odgovor preko ReceiveFrom i dešifruj ga.
        Console.WriteLine($"[TODO] UDP klijent ({_algoritam}) ka {_serverIp}:{_serverPort} još nije implementiran.");
    }
}
