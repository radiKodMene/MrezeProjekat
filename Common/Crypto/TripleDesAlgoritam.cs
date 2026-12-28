using System.Security.Cryptography;

namespace Common.Crypto;

/// <summary>
/// Implementacija TripleDES (3DES) simetričnog algoritma (24-bajtni ključ, 8-bajtni IV).
/// </summary>
public class TripleDesAlgoritam : IKriptoAlgoritam
{
    public Algoritmi tipAlgoritma {get; set;} = Algoritmi.TripleDES;
    public string Poruka { get; set; } = string.Empty;
    public string Kljuc { get; set; } = string.Empty;
    public string IV { get; set; } = string.Empty;

    public static (string KljucBase64, string IvBase64) GenerisiKljucIIv()
    {
        // TODO: Koristi TripleDES.Create() da generišeš Key (24B) i IV (8B) i vrati ih kao Base64.
        throw new NotImplementedException();
    }

    public string Enkriptuj(string originalniTekst)
    {
        // TODO: Šifruj UTF-8 bajtove pomoću TripleDES.Create() (CBC + PKCS7) i vrati Base64 string.
        throw new NotImplementedException();
    }

    public string Dekriptuj(string sifrovaniTekstBase64)
    {
        // TODO: Dekodiraj Base64 i dešifruj pomoću TripleDES.Create() koristeći Kljuc i IV.
        throw new NotImplementedException();
    }
}
