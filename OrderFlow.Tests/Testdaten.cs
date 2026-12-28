using OrderFlow.Core;

namespace OrderFlow.Tests;

// Baut Objekte, die gültig, aber uninteressant sind. Ein Test nennt nur
// den Wert, auf den es ihm ankommt.
static class Testdaten
{
    public static Lagerartikel NeuerArtikel(
        string nummer = "A-1", decimal preis = 10m, int bestand = 100) =>
        new(nummer, "Testartikel", preis, bestand);

    public static Kunde NeuerKunde(
        string name = "Testkunde", int anzahlAuftraege = 0) =>
        new(name, new("Testweg 1", "00000", "Testort"), anzahlAuftraege);
}
