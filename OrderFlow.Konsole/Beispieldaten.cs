namespace OrderFlow.Konsole;

// Füllt OrderFlow beim Start, solange es noch keine Datenbank gibt.
static class Beispieldaten
{
    public static void Fuelle(Lager lager, Kundenkartei kunden)
    {
        Artikel[] artikel =
        [
            new("A-1001", "LED-Lampe E27", 4.99m, 120),
            new("A-1002", "Steckdose weiß", 3.45m, 48),
            new("A-1003", "Kabel NYM-J 50 m", 39.90m, 8),
            new("A-1004", "Rauchmelder", 19.90m, 0)
        ];

        foreach (Artikel eintrag in artikel)
        {
            lager.VersucheHinzufuegen(eintrag);
        }

        kunden.FuegeHinzu(new Kunde("Hausverwaltung Berg", "Hagen"));
        kunden.FuegeHinzu(new Kunde("Bäckerei Yilmaz", "Dortmund"));
    }
}
