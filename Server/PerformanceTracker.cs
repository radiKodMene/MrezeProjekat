namespace Server;

/// <summary>
/// [Zadatak 8] Beleži vremena dekripcije po algoritmu i dužini poruke i prikazuje srednje vrednosti na kraju rada servera.
/// </summary>
public class PerformanceTracker
{
    private readonly Dictionary<(string Algoritam, int DuzinaBajtova), List<double>> _merenja = new();

    public void ZabeleziDekripciju(string algoritam, int duzinaBajtova, double vremeMs)
    {
        // TODO (Zadatak 8): Dodaj merenje u _merenja[(algoritam, duzinaBajtova)].
        throw new NotImplementedException();
    }

    public void IspisiIzvestaj()
    {
        // TODO (Zadatak 8): Prikaži poravnatu tabelu sa srednjim vremenima dekripcije
        // za svaki algoritam i svaku dužinu poruke.
        throw new NotImplementedException();
    }
}
