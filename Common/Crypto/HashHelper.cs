using System.Security.Cryptography;
using System.Text;

namespace Common.Crypto;

/// <summary>
/// [Zadatak 3] Pomoćna klasa za SHA-256 heširanje i prepoznavanje naziva algoritma.
/// </summary>
public static class HashHelper
{
    // TODO (Zadatak 3): Unapred izračunaj SHA-256 heševe za "DES", "RSA", "AES", "3DES"
    // i sačuvaj ih u Dictionary<string, string> (hash -> nazivAlgoritma).

    public static string IzracunajSha256(string tekst)
    {
        // TODO (Zadatak 3): Izračunaj SHA-256 heš pomoću SHA256.HashData(...)
        // i vrati ga kao heksadecimalni string (Convert.ToHexString).
        throw new NotImplementedException();
    }

    public static string? PrepoznajAlgoritam(string primljeniHash)
    {
        // TODO (Zadatak 3): Uporedi primljeniHash sa unapred heširanim vrednostima
        // i vrati naziv algoritma ("DES", "RSA", "AES", "3DES") ili null ako nije prepoznat.
        throw new NotImplementedException();
    }
}
