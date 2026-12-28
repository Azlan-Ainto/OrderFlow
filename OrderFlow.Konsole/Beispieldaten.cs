using OrderFlow.Core;

namespace OrderFlow.Konsole;

// Kunden und Aufträge zum Ausprobieren. Sobald es eine Datenbank gibt,
// kommen beide von dort.
class Beispieldaten(
    IArtikelRepository sortiment,
    IKundenRepository kunden,
    Auftragsverwaltung verwaltung)
{
    public void FuelleWennLeer()
    {
        if (kunden.LadeAlle().Count > 0)
        {
            return;
        }

        Kunde berg = LegeKundeAn("Hausverwaltung Berg",
            new("Musterweg 4", "58000", "Hagen"));
        Kunde yilmaz = LegeKundeAn("Bäckerei Yilmaz",
            new("Musterallee 17", "44000", "Dortmund"));
        Kunde lindner = LegeKundeAn("Zahnarztpraxis Lindner",
            new("Musterplatz 2", "45000", "Essen"));
        LegeKundeAn("Café Rosenow",
            new("Musterstraße 9", "58000", "Hagen"));

        // Ohne Preisliste gibt es nichts, was man bestellen könnte.
        if (sortiment.LadeAlle().Count == 0)
        {
            return;
        }

        LegeAuftragAn(berg, new(2026, 11, 5),
            ("A-1001", 30), ("D-2001", 4));
        LegeAuftragAn(yilmaz, new(2026, 11, 19),
            ("A-1002", 12), ("D-2001", 2));
        LegeAuftragAn(berg, new(2026, 12, 3),
            ("A-1003", 3), ("D-2001", 6));
        LegeAuftragAn(lindner, new(2026, 12, 10),
            ("A-1004", 10), ("A-1002", 10), ("D-2001", 8));
        LegeAuftragAn(berg, new(2026, 12, 17),
            ("A-1001", 50), ("A-1005", 8));
        LegeAuftragAn(yilmaz, new(2027, 1, 7),
            ("A-1001", 10), ("A-1005", 2));
    }

    Kunde LegeKundeAn(string name, Adresse adresse)
    {
        Kunde kunde = new(name, adresse);
        kunden.FuegeHinzu(kunde);
        return kunde;
    }

    void LegeAuftragAn(Kunde kunde, DateOnly datum,
        params (string Artikelnummer, int Menge)[] positionen)
    {
        Auftrag auftrag = new(kunde, datum);
        foreach ((string artikelnummer, int menge) in positionen)
        {
            auftrag.FuegeHinzu(sortiment.Finde(artikelnummer)!, menge);
        }

        verwaltung.NimmAn(auftrag);
    }
}
