using System.Net;
using System.Net.Sockets;

namespace Common.Models;

/// <summary>
/// [Zadatak 3] Čuva kontekst komunikacije sa pojedinačnim klijentom na serveru.
/// </summary>
public class NacinKomunikacije
{
    /// <summary>
    /// Utičnica klijenta (koristi se za TCP komunikaciju).
    /// </summary>
    public Socket? KlijentSocket { get; set; }

    /// <summary>
    /// Adresa i port klijenta (koristi se za UDP komunikaciju i ispis).
    /// </summary>
    public EndPoint? KlijentAdresa { get; set; }

    /// <summary>
    /// Prepoznati naziv algoritma ("DES", "RSA", "AES" ili "3DES").
    /// </summary>
    public string Algoritam { get; set; } = string.Empty;

    /// <summary>
    /// Korišćen ključ (Base64 za simetrične algoritme ili XML javni ključ klijenta za RSA).
    /// </summary>
    public string Kljuc { get; set; } = string.Empty;

    /// <summary>
    /// Dodatne informacije potrebne za šifrovanje (npr. Base64 IV za DES/AES/3DES).
    /// </summary>
    public string DodatneInformacije { get; set; } = string.Empty;
}
