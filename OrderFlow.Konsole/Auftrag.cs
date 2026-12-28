namespace OrderFlow.Konsole;

class Auftrag
{
    static int naechsteNummer = 1001;

    readonly List<Auftragsposition> positionen = [];

    public int Auftragsnummer { get; }
    public DateOnly Datum { get; }
    public Kunde Kunde { get; }
    public IReadOnlyList<Auftragsposition> Positionen => positionen;

    public decimal Nettosumme
    {
        get
        {
            decimal summe = 0m;
            foreach (Auftragsposition position in positionen)
            {
                summe += position.Nettosumme;
            }

            return summe;
        }
    }

    public decimal Bruttosumme =>
        Nettosumme + Preisrechner.BerechneSteuer(Nettosumme);

    public Auftrag(Kunde kunde)
    {
        Auftragsnummer = naechsteNummer++;
        Datum = DateOnly.FromDateTime(DateTime.Now);
        Kunde = kunde;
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
