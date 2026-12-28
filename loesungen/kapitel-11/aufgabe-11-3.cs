#:project ../../OrderFlow.Daten/OrderFlow.Daten.csproj

// Aufgabe 11.3: Ein Repository, das mitschreibt
// Umhüllt ein anderes, genau wie der Stammkundenrabatt aus Kapitel 7
// eine andere Rabattregel umhüllt.
using OrderFlow.Core;
using OrderFlow.Daten;

IKundenRepository kunden =
    new KundenRepositoryMitZeuge(new KundenRepositoryImSpeicher());

kunden.FuegeHinzu(new Kunde("Bäckerei Yilmaz",
    new("Musterallee 17", "44000", "Dortmund")));
Kunde kunde = kunden.Finde(10001)!;
kunde.ZieheUm(new("Musterplatz 2", "45000", "Essen"));
kunden.Aktualisiere(kunde);

class KundenRepositoryMitZeuge(IKundenRepository innen)
    : IKundenRepository
{
    public IReadOnlyCollection<Kunde> LadeAlle() => innen.LadeAlle();

    public Kunde? Finde(int kundennummer) => innen.Finde(kundennummer);

    // Erst handeln, dann melden: Vorher gibt es noch keine Nummer, und
    // nach einem Fehler wäre die Meldung gelogen.
    public void FuegeHinzu(Kunde kunde)
    {
        innen.FuegeHinzu(kunde);
        Console.WriteLine($"Neu: {kunde.Kundennummer}");
    }

    public void Aktualisiere(Kunde kunde)
    {
        innen.Aktualisiere(kunde);
        Console.WriteLine($"Geändert: {kunde.Kundennummer}");
    }
}
