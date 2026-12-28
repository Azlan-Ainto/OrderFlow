namespace OrderFlow.Konsole;

class Lagerartikel : Artikel
{
    const int Mindestbestand = 10;

    public int Bestand { get; private set; }

    public string Status => Bestand switch
    {
        0 => "ausverkauft",
        < Mindestbestand => "bald nachbestellen",
        _ => "ausreichend"
    };

    public override string Einheit => "Stück";

    public override string Verfuegbarkeit => $"{Bestand}, {Status}";

    public Lagerartikel(
        string artikelnummer, string bezeichnung,
        decimal nettopreis, int anfangsbestand)
        : base(artikelnummer, bezeichnung, nettopreis)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(anfangsbestand);
        Bestand = anfangsbestand;
    }

    // Gebucht wird nur, wenn genug da ist. Der Bestand kann dadurch
    // niemals negativ werden, egal wer diese Methode aufruft.
    public bool VersucheBuchung(int bewegung)
    {
        if (Bestand + bewegung < 0)
        {
            return false;
        }

        Bestand += bewegung;
        return true;
    }

    public override bool VersucheEntnahme(int menge) =>
        VersucheBuchung(-menge);
}
