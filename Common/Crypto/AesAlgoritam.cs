using System.Security.Cryptography;

namespace Common.Crypto;

// Implementacija AES simetricnog algoritma (256-bitni kljuc, 16-bajtni IV).
public class AesAlgoritam : IKriptoAlgoritam
{
    public Algoritmi tipAlgoritma {get; set;} = Algoritmi.AES;
    public string Poruka { get; set; } = string.Empty;
    public string Kljuc { get; set; } = string.Empty;
    public string IV { get; set; } = string.Empty;

    public static (string KljucBase64, string IvBase64) GenerisiKljucIIv()
    {
        // TODO: Koristi Aes.Create() da generišeš Key (32B) i IV (16B) i vrati ih kao Base64.
        throw new NotImplementedException();
    }

    public string Enkriptuj(string originalniTekst)
    {
        // TODO: Šifruj UTF-8 bajtove pomoću Aes.Create() (CBC + PKCS7) i vrati Base64 string.
        throw new NotImplementedException();
    }

    public string Dekriptuj(string sifrovaniTekstBase64)
    {
        // TODO: Dekodiraj Base64 i dešifruj pomoću Aes.Create() koristeći Kljuc i IV.
        throw new NotImplementedException();
    }
}
