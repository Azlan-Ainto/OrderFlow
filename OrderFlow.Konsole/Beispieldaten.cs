using OrderFlow.Core;

namespace OrderFlow.Konsole;

// Kunden und Aufträge zum Ausprobieren. Sobald es eine Datenbank gibt,
// kommen beide von dort.
class Beispieldaten(
    IArtikelRepository sortiment,
    IKundenRepository kunden,
    Auftragsverwaltung verwaltung)
{
    public async Task FuelleWennLeerAsync()
    {
        if ((await kunden.LadeAlleAsync()).Count > 0)
        {
            return;
        }

        Kunde berg = await LegeKundeAnAsync("Hausverwaltung Berg",
            new("Musterweg 4", "58000", "Hagen"));
        Kunde yilmaz = await LegeKundeAnAsync("Bäckerei Yilmaz",
            new("Musterallee 17", "44000", "Dortmund"));
        Kunde lindner = await LegeKundeAnAsync("Zahnarztpraxis Lindner",
            new("Musterplatz 2", "45000", "Essen"));
        await LegeKundeAnAsync("Café Rosenow",
            new("Musterstraße 9", "58000", "Hagen"));

        // Ohne Preisliste gibt es nichts, was man bestellen könnte.
        if ((await sortiment.LadeAlleAsync()).Count == 0)
        {
            return;
        }

        await LegeAuftragAnAsync(berg, new(2026, 11, 5),
            ("A-1001", 30), ("D-2001", 4));
        await LegeAuftragAnAsync(yilmaz, new(2026, 11, 19),
            ("A-1002", 12), ("D-2001", 2));
        await LegeAuftragAnAsync(berg, new(2026, 12, 3),
            ("A-1003", 3), ("D-2001", 6));
        await LegeAuftragAnAsync(lindner, new(2026, 12, 10),
            ("A-1004", 10), ("A-1002", 10), ("D-2001", 8));
        await LegeAuftragAnAsync(berg, new(2026, 12, 17),
            ("A-1001", 50), ("A-1005", 8));
        await LegeAuftragAnAsync(yilmaz, new(2027, 1, 7),
            ("A-1001", 10), ("A-1005", 2));
    }

    async Task<Kunde> LegeKundeAnAsync(string name, Adresse adresse)
    {
        Kunde kunde = new(name, adresse);
        await kunden.FuegeHinzuAsync(kunde);
        return kunde;
    }

    async Task LegeAuftragAnAsync(Kunde kunde, DateOnly datum,
        params (string Artikelnummer, int Menge)[] positionen)
    {
        Auftrag auftrag = new(kunde, datum);
        foreach ((string artikelnummer, int menge) in positionen)
        {
            Artikel? artikel = await sortiment.FindeAsync(artikelnummer);
            auftrag.FuegeHinzu(artikel!, menge);
        }

        await verwaltung.NimmAnAsync(auftrag);
    }
}
