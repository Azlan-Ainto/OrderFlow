namespace OrderFlow.Core;

public class Auftrag
{
    readonly List<Auftragsposition> positionen = [];

    // 0 bedeutet: noch nicht gespeichert.
    public int Auftragsnummer { get; private set; }
    public DateOnly Datum { get; }
    public Kunde Kunde { get; }
    public IReadOnlyList<Auftragsposition> Positionen => positionen;

    // null bedeutet: Der Auftrag gilt.
    public DateOnly? StorniertAm { get; private set; }
    public bool IstStorniert => StorniertAm is not null;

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

    // Der Auftrag bleibt erhalten, er gilt nur nicht mehr. Die Ware
    // kommt zurück, und zwar genau einmal.
    public void Storniere(DateOnly datum)
    {
        if (IstStorniert)
        {
            throw new GeschaeftsregelException(
                $"Auftrag {Auftragsnummer} ist schon storniert.");
        }

        StorniertAm = datum;
        foreach (Auftragsposition position in positionen)
        {
            position.Artikel.NimmZurueck(position.Menge);
        }
    }
}
