namespace OrderFlow.Konsole;

// Was alles, das man verkaufen kann, gemeinsam hat. "abstract":
// Einen Artikel an sich gibt es nicht, nur Lagerartikel und
// Dienstleistungen.
abstract class Artikel
{
    public string Artikelnummer { get; }
    public string Bezeichnung { get; }
    public decimal Nettopreis { get; private set; }

    public abstract string Einheit { get; }
    public abstract string Verfuegbarkeit { get; }

    protected Artikel(
        string artikelnummer, string bezeichnung, decimal nettopreis)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(artikelnummer);
        ArgumentException.ThrowIfNullOrWhiteSpace(bezeichnung);

        Artikelnummer = artikelnummer;
        Bezeichnung = bezeichnung;
        AenderePreis(nettopreis);
    }

    public void AenderePreis(decimal neuerPreis)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(neuerPreis);
        Nettopreis = neuerPreis;
    }

    public abstract bool VersucheEntnahme(int menge);

    // Der Normalfall. Wer davon abweicht, überschreibt ihn.
    public virtual decimal ErmittleRabattsatz(
        int menge, IRabattregel rabattregel) =>
        rabattregel.BerechneRabattsatz(menge);

    public override string ToString() =>
        $"{Artikelnummer} {Bezeichnung}";
}
