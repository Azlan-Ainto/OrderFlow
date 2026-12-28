#:project ../../OrderFlow.Core/OrderFlow.Core.csproj
#:property PublishAot=false

// Aufgabe 16.1: Finde die Fehler
//
// 1. Der Parameter jahr wird nicht benutzt. Gerechnet wird immer mit
//    dem laufenden Jahr.
// 2. DateTime.Now macht das Ergebnis vom Tag abhängig, an dem jemand
//    nachsieht. Mit der Korrektur von 1. verschwindet es.
// 3. Ein Umsatz als double ist ungenau. Beträge sind decimal.
// 4. Die Bruttosumme enthält die Mehrwertsteuer. Unsere Auswertungen
//    rechnen netto.
// 5. Stornierte Aufträge zählen mit.
// 6. Console.WriteLine hat im Kern nichts verloren.
using OrderFlow.Core;

Kunde kunde = new("Testkunde", new("Testweg 1", "00000", "Testort"));
List<Auftrag> auftraege =
[
    NeuerAuftrag(new(2026, 12, 31), 100m),
    NeuerAuftrag(new(2027, 1, 1), 10m),
    NeuerAuftrag(new(2027, 12, 31), 5m),
    NeuerAuftrag(new(2027, 6, 1), 1000m)
];
auftraege[3].Storniere(new(2027, 6, 2));

// Von Hand gerechnet: 10 + 5 = 15
Console.WriteLine(ErmittleJahresumsatz(auftraege, 2027));

static decimal ErmittleJahresumsatz(
    IEnumerable<Auftrag> auftraege, int jahr) =>
    auftraege
        .Where(auftrag => !auftrag.IstStorniert
            && auftrag.Datum.Year == jahr)
        .Sum(auftrag => auftrag.Nettosumme);

Auftrag NeuerAuftrag(DateOnly datum, decimal preis)
{
    Auftrag auftrag = new(kunde, datum);
    auftrag.FuegeHinzu(new Lagerartikel("A-1", "Test", preis, 1), 1);
    return auftrag;
}
