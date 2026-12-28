namespace Common.Models;

/// <summary>
/// Tip mrežne poruke u protokolu između klijenta i servera.
/// </summary>
public enum TipPoruke
{
    Handshake,
    HandshakeOk,
    Poruka,
    Odgovor,
    Kraj
}
