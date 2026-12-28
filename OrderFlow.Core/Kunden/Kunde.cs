namespace OrderFlow.Core;

public class Kunde
{
    const int AuftraegeBisStammkunde = 3;

    // Gehört der Klasse, nicht dem einzelnen Kunden: Alle zählen
    // gemeinsam weiter, deshalb bekommt keiner eine doppelte Nummer.
    static int naechsteNummer = 10001;

    public int Kundennummer { get; }
    public string Name { get; }
    public Adresse Adresse { get; private set; }
    public int AnzahlAuftraege { get; private set; }
    public IRabattregel Rabattregel { get; private set; } =
        new Mengenrabatt();

    public Kunde(string name, Adresse adresse)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Kundennummer = naechsteNummer++;
        Name = name;
        Adresse = adresse;
    }

    public void ZieheUm(Adresse neueAdresse) => Adresse = neueAdresse;

    // Die Regel wechselt genau einmal. Prüften wir auf ">=", würde bei
    // jedem weiteren Auftrag noch ein Treuebonus dazukommen.
    public void VermerkeAuftrag()
    {
        AnzahlAuftraege++;
        if (AnzahlAuftraege == AuftraegeBisStammkunde)
        {
            Rabattregel = new Stammkundenrabatt(Rabattregel);
        }
    }

    public override string ToString() => $"{Kundennummer} {Name}";
}
