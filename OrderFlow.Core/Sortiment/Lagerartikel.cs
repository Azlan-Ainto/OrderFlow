namespace OrderFlow.Core;

public class Lagerartikel : Artikel
{
    const int UeblicherMindestbestand = 10;

    public int Bestand { get; private set; }
    public int Mindestbestand { get; private set; } =
        UeblicherMindestbestand;

    public bool IstKnapp => Bestand < Mindestbestand;

    public string Status => Bestand switch
    {
        0 => "ausverkauft",
        _ => IstKnapp ? "bald nachbestellen" : "ausreichend"
    };

    public override string Einheit => "Stück";

    public override string Verfuegbarkeit => $"{Bestand}, {Status}";

    public Lagerartikel(
        string artikelnummer, string bezeichnung,
        decimal nettopreis, int bestand)
        : base(artikelnummer, bezeichnung, nettopreis)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bestand);
        Bestand = bestand;
    }

    public void LegeMindestbestandFest(int menge)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(menge);
        Mindestbestand = menge;
    }

    public void BucheZugang(int menge)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(menge);
        Bestand += menge;
    }

    // Erst prüfen, dann ändern: Wird die Ausnahme ausgelöst, ist der
    // Bestand noch derselbe wie vorher.
    public override void Entnehme(int menge)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(menge);
        if (menge > Bestand)
        {
            throw new BestandNichtAusreichendException(this, menge);
        }

        Bestand -= menge;
    }

    public override void NimmZurueck(int menge) => BucheZugang(menge);
}
