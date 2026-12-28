namespace OrderFlow.Core;

public class Kunde
{
    const int AuftraegeBisStammkunde = 3;

    // 0 bedeutet: noch nicht gespeichert.
    public int Kundennummer { get; private set; }
    public string Name { get; }
    public Adresse Adresse { get; private set; }
    public int AnzahlAuftraege { get; private set; }

    // Berechnet statt gespeichert: So passt die Regel immer zur Zahl
    // der Aufträge, auch wenn der Kunde gerade erst geladen wurde.
    public IRabattregel Rabattregel =>
        AnzahlAuftraege >= AuftraegeBisStammkunde
            ? new Stammkundenrabatt(new Mengenrabatt())
            : new Mengenrabatt();

    public Kunde(string name, Adresse adresse, int anzahlAuftraege = 0)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(anzahlAuftraege);

        Name = name;
        Adresse = adresse;
        AnzahlAuftraege = anzahlAuftraege;
    }

    // Nur für den Datenspeicher. Er erzeugt ein leeres Objekt und trägt
    // danach die gespeicherten Werte ein.
    Kunde()
    {
        Name = null!;
        Adresse = null!;
    }

    // Die Nummer kommt vom Datenspeicher, und zwar genau einmal.
    public void WeiseNummerZu(int kundennummer)
    {
        if (Kundennummer != 0)
        {
            throw new InvalidOperationException(
                $"{this} hat schon eine Nummer.");
        }

        Kundennummer = kundennummer;
    }

    public void ZieheUm(Adresse neueAdresse) => Adresse = neueAdresse;

    public void VermerkeAuftrag() => AnzahlAuftraege++;

    public void VermerkeStorno()
    {
        if (AnzahlAuftraege == 0)
        {
            throw new InvalidOperationException(
                $"{this} hat keinen Auftrag.");
        }

        AnzahlAuftraege--;
    }

    public override string ToString() => $"{Kundennummer} {Name}";
}
