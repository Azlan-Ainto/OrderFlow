namespace OrderFlow.Konsole;

class Kunde
{
    // Gehört der Klasse, nicht dem einzelnen Kunden: Alle zählen
    // gemeinsam weiter, deshalb bekommt keiner eine doppelte Nummer.
    static int naechsteNummer = 10001;

    public int Kundennummer { get; }
    public string Name { get; }
    public string Ort { get; }

    public Kunde(string name, string ort)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(ort);

        Kundennummer = naechsteNummer++;
        Name = name;
        Ort = ort;
    }
}
