using System.Net;
using System.Net.Sockets;
using Common;

namespace Client;

/// <summary>
/// [Zadaci 2, 3, 6] TCP klijent: povezivanje, SHA handshake, slanje šifrovanih poruka i dekripcija odgovora.
/// </summary>
public class TcpClientHandler
{
    private readonly string _serverIp;
    private readonly int _serverPort;
    private readonly Algoritmi _algoritam;

    public TcpClientHandler(string serverIp, int serverPort, Algoritmi algoritam)
    {
        _serverIp = serverIp;
        _serverPort = serverPort;
        _algoritam = algoritam;
    }

    public void Pokreni()
    {
        Socket clientSocket = new Socket(SocketType.Dgram, ProtocolType.Tcp);
        // TODO (Zadatak 2): Kreiraj TCP Socket i pozovi Connect(IPAddress.Parse(_serverIp), _serverPort).
        // TODO (Zadatak 3): Generiši ključ (+ IV za simetrične, ili RSA par ključeva),
        // izračunaj SHA-256 heš naziva algoritma i pošalji Handshake poruku. Sačekaj HandshakeOk.
        // TODO (Zadatak 6): U petlji učitavaj poruke sa konzole (ili komandu za test različitih dužina),
        // šifruj izabranim algoritmom, pošalji serveru, primi Odgovor i dešifruj ga.
        // Na unos "kraj" pošalji TipPoruke.Kraj, pozovi Shutdown i Close.
        Console.WriteLine($"[TODO] TCP klijent ({_algoritam}) ka {_serverIp}:{_serverPort} još nije implementiran.");
    }
}
