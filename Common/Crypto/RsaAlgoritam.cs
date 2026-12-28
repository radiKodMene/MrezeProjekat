using System.Security.Cryptography;

namespace Common.Crypto;

/// <summary>
/// [Zadatak 5] Implementacija RSA asimetričnog algoritma (2048-bitni par ključeva, OAEP-SHA256).
/// </summary>
public class RsaAlgoritam : IKriptoAlgoritam
{
    public Algoritmi tipAlgoritma {get; set;} = Algoritmi.RSA;
    public string Poruka { get; set; } = string.Empty;

    /// <summary>
    /// Javni ključ primaoca u XML formatu (koristi se za enkripciju).
    /// </summary>
    public string Kljuc { get; set; } = string.Empty;

    /// <summary>
    /// Sopstveni privatni ključ u XML formatu (koristi se za dekripciju).
    /// </summary>
    public string PrivatniKljuc { get; set; } = string.Empty;

    public static (string JavniXml, string PrivatniXml) GenerisiParKljuceva()
    {
        // TODO (Zadatak 5): Kreiraj RSA.Create(2048) i vrati (rsa.ToXmlString(false), rsa.ToXmlString(true)).
        throw new NotImplementedException();
    }

    public string Enkriptuj(string originalniTekst)
    {
        // TODO (Zadatak 5): Šifruj UTF-8 bajtove javnim ključem (Kljuc) uz RSAEncryptionPadding.OaepSHA256.
        // Napomena za Zadatak 8: ako je poruka duža od 190 bajtova, podeli je na blokove od po <= 190 B.
        throw new NotImplementedException();
    }

    public string Dekriptuj(string sifrovaniTekstBase64)
    {
        // TODO (Zadatak 5): Dešifruj Base64 bajtove privatnim ključem (PrivatniKljuc) uz OaepSHA256.
        // Ako koristiš blokovsko šifrovanje, seci na blokove po 256 B (veličina 2048-bitnog RSA bloka).
        throw new NotImplementedException();
    }
}
