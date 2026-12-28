namespace OrderFlow.Konsole;

// Die Artikel kommen jetzt aus einer Datei. Die Kunden folgen, sobald
// es eine Datenbank gibt.
static class Beispieldaten
{
    public static void Fuelle(Kundenkartei kunden)
    {
        kunden.FuegeHinzu(new Kunde("Hausverwaltung Berg",
            new Adresse("Musterweg 4", "58000", "Hagen")));
        kunden.FuegeHinzu(new Kunde("Bäckerei Yilmaz",
            new Adresse("Musterallee 17", "44000", "Dortmund")));
    }
}
