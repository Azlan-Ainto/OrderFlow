namespace OrderFlow.Core;

public class Auftragsposition
{
    public Artikel Artikel { get; }
    public int Menge { get; }
    public decimal Einzelpreis { get; }
    public decimal Rabattsatz { get; }

    public decimal Nettosumme =>
        Preisrechner.BerechneNettosumme(Einzelpreis, Menge, Rabattsatz);

    public Auftragsposition(
        Artikel artikel, int menge, IRabattregel rabattregel)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(menge);
        Artikel = artikel;
        Menge = menge;

        // Preis und Rabatt werden festgehalten. Ändern sie sich später,
        // darf sich ein alter Auftrag nicht mitändern.
        Einzelpreis = artikel.Nettopreis;
        Rabattsatz = artikel.ErmittleRabattsatz(menge, rabattregel);
    }

    // Nur für den Datenspeicher, siehe Kunde.
    Auftragsposition() => Artikel = null!;
}
