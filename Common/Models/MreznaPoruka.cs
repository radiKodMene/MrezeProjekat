namespace Common.Models;

/// <summary>
/// Omotač (envelope) za sve poruke koje se razmenjuju između klijenta i servera.
/// Serijalizuje se u JSON (zamena za BinaryFormatter u .NET 10).
/// </summary>
public class MreznaPoruka
{
    public TipPoruke Tip { get; set; }
    public string? AlgoritamHash { get; set; }
    public string? Kljuc { get; set; }
    public string? DodatneInformacije { get; set; }
    public string? Sadrzaj { get; set; }
}
