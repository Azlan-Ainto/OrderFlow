namespace OrderFlow.Konsole;

// Kunden und Aufträge zum Ausprobieren. Sobald es eine Datenbank gibt,
// kommen beide von dort.
static class Beispieldaten
{
    public static void FuelleKunden(Kundenkartei kunden)
    {
        kunden.FuegeHinzu(new Kunde("Hausverwaltung Berg",
            new Adresse("Musterweg 4", "58000", "Hagen")));
        kunden.FuegeHinzu(new Kunde("Bäckerei Yilmaz",
            new Adresse("Musterallee 17", "44000", "Dortmund")));
        kunden.FuegeHinzu(new Kunde("Zahnarztpraxis Lindner",
            new Adresse("Musterplatz 2", "45000", "Essen")));
        kunden.FuegeHinzu(new Kunde("Café Rosenow",
            new Adresse("Musterstraße 9", "58000", "Hagen")));
    }

    public static void FuelleAuftraege(
        Lager lager, Kundenkartei kunden, List<Auftrag> auftraege)
    {
        // Ohne Preisliste gibt es nichts, was man bestellen könnte.
        if (lager.AlleArtikel.Count == 0)
        {
            return;
        }

        LegeAn(new(2026, 11, 5), 10001, ("A-1001", 30), ("D-2001", 4));
        LegeAn(new(2026, 11, 19), 10002, ("A-1002", 12), ("D-2001", 2));
        LegeAn(new(2026, 12, 3), 10001, ("A-1003", 3), ("D-2001", 6));
        LegeAn(new(2026, 12, 10), 10003, ("A-1004", 10), ("A-1002", 10),
            ("D-2001", 8));
        LegeAn(new(2026, 12, 17), 10001, ("A-1001", 50), ("A-1005", 8));
        LegeAn(new(2027, 1, 7), 10002, ("A-1001", 10), ("A-1005", 2));

        void LegeAn(DateOnly datum, int kundennummer,
            params (string Artikelnummer, int Menge)[] positionen)
        {
            Kunde kunde = kunden.Finde(kundennummer)!;
            Auftrag auftrag = new(kunde, datum);
            foreach ((string artikelnummer, int menge) in positionen)
            {
                auftrag.FuegeHinzu(lager.Finde(artikelnummer)!, menge);
            }

            auftraege.Add(auftrag);
            kunde.VermerkeAuftrag();
        }
    }
}
