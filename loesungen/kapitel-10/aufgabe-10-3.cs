#:project ../../OrderFlow.Core/OrderFlow.Core.csproj
#:package Microsoft.Extensions.Logging.Abstractions@11.0.1

// Aufgabe 10.3: Eine zweite Oberfläche für denselben Kern
// Schreibt eine Bestellliste, die sich in jeder Tabellenkalkulation
// öffnen lässt. An OrderFlow.Core musste dafür nichts geändert werden.
using System.Globalization;
using Microsoft.Extensions.Logging.Abstractions;
using OrderFlow.Core;

CultureInfo.CurrentCulture = new CultureInfo("de-DE");

string pfad = args.Length > 0
    ? args[0]
    : Path.Combine("OrderFlow.Konsole", "daten", "artikel.csv");

// NullLogger erfüllt den Vertrag ILogger und tut nichts.
Artikelimport import = new(NullLogger<Artikelimport>.Instance);
List<Artikel> alleArtikel = import.Lade(pfad);

Console.WriteLine("Nummer;Bezeichnung;Bestand");
foreach (Lagerartikel artikel in
    Auswertung.ErmittleKritischeBestaende(alleArtikel))
{
    Console.WriteLine($"{artikel.Artikelnummer};" +
        $"{artikel.Bezeichnung};{artikel.Bestand}");
}
