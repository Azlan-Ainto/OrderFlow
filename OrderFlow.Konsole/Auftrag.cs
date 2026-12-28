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

    // Position und Lagerbuchung gehören zusammen. Entweder passiert
    // beides oder keines von beiden.
    public bool VersucheHinzufuegen(Artikel artikel, int menge)
    {
        if (!artikel.VersucheEntnahme(menge))
        {
            return false;
        }

        positionen.Add(new Auftragsposition(
            artikel, menge, Kunde.Rabattregel));
        return true;
    }
}
