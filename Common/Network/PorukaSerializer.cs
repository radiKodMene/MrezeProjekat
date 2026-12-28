using System.Net.Sockets;
using System.Text.Json;
using Common.Models;

namespace Common.Network;

/// <summary>
/// Serijalizacija MreznaPoruka u JSON bajtove (.NET 10 zamena za BinaryFormatter)
/// i pomoćne metode za TCP framing (4-bajtni prefiks dužine).
/// </summary>
public static class PorukaSerializer
{
    public static byte[] Serijalizuj(MreznaPoruka poruka)
    {
        // TODO: Koristi JsonSerializer.SerializeToUtf8Bytes(poruka).
        throw new NotImplementedException();
    }

    public static MreznaPoruka? Deserijalizuj(byte[] podaci, int duzina)
    {
        // TODO: Koristi JsonSerializer.Deserialize<MreznaPoruka>(podaci.AsSpan(0, duzina)).
        throw new NotImplementedException();
    }

    public static void PosaljiTcpPoruku(Socket socket, MreznaPoruka poruka)
    {
        // TODO: Serijalizuj poruku, spakuj 4-bajtnu dužinu (BitConverter.GetBytes(payload.Length))
        // ispred sadržaja i pošalji sve bajtove preko TCP utičnice.
        throw new NotImplementedException();
    }

    public static MreznaPoruka? PrimiTcpPoruku(Socket socket)
    {
        // TODO: Pročitaj tačno 4 bajta za dužinu, zatim čitaj u petlji dok ne skupiš tačno toliko bajtova.
        // Ako Receive vrati 0, druga strana je zatvorila vezu (vrati null).
        throw new NotImplementedException();
    }
}
