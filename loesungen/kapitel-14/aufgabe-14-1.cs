#:project ../../OrderFlow.Daten/OrderFlow.Daten.csproj
#:property PublishAot=false

// Aufgabe 14.1: Von SQL nach LINQ
// Vorher OrderFlow einmal starten, damit es die Datenbank gibt.
using Microsoft.EntityFrameworkCore;
using OrderFlow.Core;
using OrderFlow.Daten;

string datenbank = Path.Combine("OrderFlow.Konsole", "bin", "Debug",
    "net10.0", "daten", "orderflow.db");
using OrderFlowKontext kontext = new(
    new DbContextOptionsBuilder<OrderFlowKontext>()
        .UseSqlite($"Data Source={datenbank}").Options);

// 1. Der billigste Artikel, der auf Lager ist
string? billigster = kontext.Artikel.OfType<Lagerartikel>()
    .Where(artikel => artikel.Bestand > 0)
    .OrderBy(artikel => artikel.Nettopreis)
    .Select(artikel => artikel.Bezeichnung)
    .FirstOrDefault();
Console.WriteLine(billigster);

// 2. Zahl der Aufträge je Kunde, auch wenn es keine sind
var zahlen = kontext.Kunden
    .Select(kunde => new
    {
        kunde.Name,
        Anzahl = kontext.Auftraege.Count(
            auftrag => auftrag.Kunde.Kundennummer == kunde.Kundennummer)
    })
    .OrderByDescending(zeile => zeile.Anzahl)
    .ThenBy(zeile => zeile.Name);
foreach (var zeile in zahlen)
{
    Console.WriteLine($"{zeile.Anzahl} {zeile.Name}");
}

// 3. Wer hat Rauchmelder gekauft?
var kaeufer = kontext.Auftraege
    .Where(auftrag => auftrag.Positionen.Any(
        position => position.Artikel.Bezeichnung == "Rauchmelder"))
    .Select(auftrag => auftrag.Kunde.Name)
    .Distinct();
Console.WriteLine(string.Join(", ", kaeufer));
