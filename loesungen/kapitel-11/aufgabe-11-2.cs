#:project ../../OrderFlow.Daten/OrderFlow.Daten.csproj

// Aufgabe 11.2: Von Hand verdrahten
// Derselbe Aufbau wie in Program.cs, nur ohne Container. Von innen
// nach außen: Zuerst entsteht, was selbst nichts braucht.
using Microsoft.Extensions.Logging.Abstractions;
using OrderFlow.Core;
using OrderFlow.Daten;

ArtikelRepositoryImSpeicher sortiment = new();
KundenRepositoryImSpeicher kunden = new();
AuftragRepositoryImSpeicher auftraege = new();
Auftragsverwaltung verwaltung = new(
    auftraege, kunden, sortiment, TimeProvider.System,
    NullLogger<Auftragsverwaltung>.Instance);

Lagerartikel lampe = new("A-1001", "LED-Lampe E27", 4.99m, 120);
sortiment.VersucheHinzufuegen(lampe);

Kunde kunde = new("Hausverwaltung Berg",
    new("Musterweg 4", "58000", "Hagen"));
kunden.FuegeHinzu(kunde);

Auftrag auftrag = verwaltung.Beginne(kunde);
auftrag.FuegeHinzu(lampe, 20);
verwaltung.NimmAn(auftrag);

Console.WriteLine($"Auftrag {auftrag.Auftragsnummer}");
Console.WriteLine($"Neuer Bestand: {lampe.Bestand}");
