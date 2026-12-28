namespace OrderFlow.Core;

public class Auftrag
{
    readonly List<Auftragsposition> positionen = [];

    // 0 bedeutet: noch nicht gespeichert.
    public int Auftragsnummer { get; private set; }
    public DateOnly Datum { get; }
    public Kunde Kunde { get; }
    public IReadOnlyList<Auftragsposition> Positionen => positionen;

    public decimal Nettosumme =>
        positionen.Sum(position => position.Nettosumme);

    public decimal Bruttosumme =>
        Nettosumme + Preisrechner.BerechneSteuer(Nettosumme);

    public Auftrag(Kunde kunde, DateOnly datum)
    {
        Kunde = kunde;
        Datum = datum;
    }

    // Nur für den Datenspeicher, siehe Kunde.
    Auftrag() => Kunde = null!;

    // Die Nummer kommt vom Datenspeicher, und zwar genau einmal.
    public void WeiseNummerZu(int auftragsnummer)
    {
        if (Auftragsnummer != 0)
        {
            throw new InvalidOperationException(
                $"Auftrag {Auftragsnummer} hat schon eine Nummer.");
        }

        Auftragsnummer = auftragsnummer;
    }

    // Alles, was scheitern kann, kommt zuerst. Löst die Entnahme eine
    // Ausnahme aus, wurde die Position noch nicht eingetragen.
    public void FuegeHinzu(Artikel artikel, int menge)
    {
        Auftragsposition position =
            new(artikel, menge, Kunde.Rabattregel);
        artikel.Entnehme(menge);
        positionen.Add(position);
    }
}
