using System.Security.Cryptography;

namespace Common.Crypto;

/// <summary>
/// [Zadatak 4] Implementacija DES algoritma (64-bit blok, 8-bajtni ključ i 8-bajtni IV).
/// </summary>
public class DesAlgoritam : IKriptoAlgoritam
{
    public Algoritmi tipAlgoritma {get; set;} = Algoritmi.DES;
    public string Poruka { get; set; } = string.Empty;
    public string Kljuc { get; set; } = string.Empty;
    public string IV { get; set; } = string.Empty;

    public static (string KljucBase64, string IvBase64) GenerisiKljucIIv()
    {
        // TODO (Zadatak 4): Koristi DES.Create() da generišeš validan Key (8B) i IV (8B)
        // i vrati ih kao Base64 stringove.
        throw new NotImplementedException();
    }

    public string Enkriptuj(string originalniTekst)
    {
        // TODO (Zadatak 4): Postavi Poruka = originalniTekst, šifruj UTF-8 bajtove
        // pomoću DES.Create() (CipherMode.CBC, PaddingMode.PKCS7) i vrati Base64 string.
        throw new NotImplementedException();
    }

    public string Dekriptuj(string sifrovaniTekstBase64)
    {
        // TODO (Zadatak 4): Dekodiraj Base64, dešifruj pomoću DES.Create()
        // koristeći Kljuc i IV, pa vrati originalni UTF-8 string.
        throw new NotImplementedException();
    }
}
