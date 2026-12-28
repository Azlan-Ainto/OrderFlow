namespace OrderFlow.Konsole;

class Auftrag
{
    static int naechsteNummer = 1001;

    public int Auftragsnummer { get; }
    public DateOnly Datum { get; }
    public Kunde Kunde { get; }
    public Artikel Artikel { get; }
    public int Menge { get; }
    public decimal Einzelpreis { get; }

    public decimal Nettosumme =>
        Preisrechner.BerechneNettosumme(Einzelpreis, Menge);

    public decimal Bruttosumme =>
        Preisrechner.BerechneBruttosumme(Einzelpreis, Menge);

    public Auftrag(Kunde kunde, Artikel artikel, int menge)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(menge);

        Auftragsnummer = naechsteNummer++;
        Datum = DateOnly.FromDateTime(DateTime.Now);
        Kunde = kunde;
        Artikel = artikel;
        Menge = menge;

        // Der Preis wird festgehalten. Wird der Artikel später teurer,
        // darf sich ein alter Auftrag nicht mehr ändern.
        Einzelpreis = artikel.Nettopreis;
    }
}
