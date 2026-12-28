namespace OrderFlow.Konsole;

class Auftragsposition
{
    public Artikel Artikel { get; }
    public int Menge { get; }
    public decimal Einzelpreis { get; }

    public decimal Nettosumme =>
        Preisrechner.BerechneNettosumme(Einzelpreis, Menge);

    public Auftragsposition(Artikel artikel, int menge)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(menge);
        Artikel = artikel;
        Menge = menge;

        // Der Preis wird festgehalten. Wird der Artikel später teurer,
        // darf sich ein alter Auftrag nicht mehr ändern.
        Einzelpreis = artikel.Nettopreis;
    }
}
