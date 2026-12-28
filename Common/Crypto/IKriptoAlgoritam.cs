namespace Common.Crypto;

/// <summary>
/// Zajednički interfejs za sve algoritme šifrovanja (DES, RSA, AES, 3DES).
/// </summary>
public interface IKriptoAlgoritam
{
    Algoritmi tipAlgoritma { get; set;}
    string Poruka { get; set; }
    string Kljuc { get; set; }

    string Enkriptuj(string originalniTekst);
    string Dekriptuj(string sifrovaniTekstBase64);
}
