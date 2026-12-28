namespace OrderFlow.Konsole;

class Artikel
{
    const int Mindestbestand = 10;

    public string Artikelnummer { get; }
    public string Bezeichnung { get; }
    public decimal Nettopreis { get; private set; }
    public int Bestand { get; private set; }

    public string Status => Bestand switch
    {
        0 => "ausverkauft",
        < Mindestbestand => "bald nachbestellen",
        _ => "ausreichend"
    };

    public Artikel(
        string artikelnummer, string bezeichnung,
        decimal nettopreis, int anfangsbestand)
    {
        // Ein Artikel ohne Nummer oder mit negativem Preis darf gar
        // nicht erst entstehen. Danach muss niemand mehr nachprüfen.
        ArgumentException.ThrowIfNullOrWhiteSpace(artikelnummer);
        ArgumentException.ThrowIfNullOrWhiteSpace(bezeichnung);
        ArgumentOutOfRangeException.ThrowIfNegative(anfangsbestand);

        Artikelnummer = artikelnummer;
        Bezeichnung = bezeichnung;
        Bestand = anfangsbestand;
        AenderePreis(nettopreis);
    }

    public void AenderePreis(decimal neuerPreis)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(neuerPreis);
        Nettopreis = neuerPreis;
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
}
