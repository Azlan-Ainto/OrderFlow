namespace OrderFlow.Core;

// Beantwortet Fragen an die Daten. Keine Methode verändert etwas, und
// keine schreibt auf den Bildschirm.
public static class Auswertung
{
    public static List<Lagerartikel> ErmittleKritischeBestaende(
        IEnumerable<Artikel> alleArtikel) =>
        alleArtikel
            .OfType<Lagerartikel>()
            .Where(artikel => artikel.IstKnapp)
            .OrderBy(artikel => artikel.Bestand)
            .ToList();

    public static List<Monatsumsatz> ErmittleMonatsumsaetze(
        IEnumerable<Auftrag> auftraege) =>
        NurGueltige(auftraege)
            .GroupBy(auftrag => ErsterDesMonats(auftrag.Datum))
            .Select(gruppe => new Monatsumsatz(
                gruppe.Key,
                gruppe.Count(),
                gruppe.Sum(auftrag => auftrag.Nettosumme)))
            .OrderBy(umsatz => umsatz.Monat)
            .ToList();

    // Bei gleichem Umsatz entscheidet der Name. Ohne diese Regel hinge
    // die Reihenfolge davon ab, wer zuerst bestellt hat.
    public static List<Kundenumsatz> ErmittleTopKunden(
        IEnumerable<Auftrag> auftraege, int anzahl) =>
        NurGueltige(auftraege)
            .GroupBy(auftrag => auftrag.Kunde)
            .Select(gruppe => new Kundenumsatz(
                gruppe.Key,
                gruppe.Count(),
                gruppe.Sum(auftrag => auftrag.Nettosumme)))
            .OrderByDescending(umsatz => umsatz.Nettosumme)
            .ThenBy(umsatz => umsatz.Kunde.Name)
            .Take(anzahl)
            .ToList();

    public static List<Artikelabsatz> ErmittleArtikelabsatz(
        IEnumerable<Auftrag> auftraege) =>
        NurGueltige(auftraege)
            .SelectMany(auftrag => auftrag.Positionen)
            .GroupBy(position => position.Artikel)
            .Select(gruppe => new Artikelabsatz(
                gruppe.Key,
                gruppe.Sum(position => position.Menge),
                gruppe.Sum(position => position.Nettosumme)))
            .OrderByDescending(absatz => absatz.Nettosumme)
            .ToList();

    // Stornierte Aufträge sind kein Umsatz.
    static IEnumerable<Auftrag> NurGueltige(
        IEnumerable<Auftrag> auftraege) =>
        auftraege.Where(auftrag => !auftrag.IstStorniert);

    static DateOnly ErsterDesMonats(DateOnly datum) =>
        new(datum.Year, datum.Month, 1);
}
