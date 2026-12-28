// OrderFlow – Kapitel 10: Geschäftslogik in OrderFlow.Core
using System.Globalization;
using System.Text;
using Microsoft.Extensions.Logging;
using OrderFlow.Core;
using OrderFlow.Konsole;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

using ILoggerFactory protokolle = Protokollierung.Erstelle();
ILogger protokoll = protokolle.CreateLogger("OrderFlow");
protokoll.LogInformation("OrderFlow gestartet");

Lager lager = new();
Kundenkartei kunden = new();
Auftragsverwaltung verwaltung = new();

LadeArtikel();
Beispieldaten.FuelleKunden(kunden);
Beispieldaten.FuelleAuftraege(lager, kunden, verwaltung);

Hauptmenue hauptmenue = new(lager, kunden, verwaltung, protokoll);
hauptmenue.Starte();

protokoll.LogInformation("OrderFlow beendet");
Console.WriteLine("Bis zum nächsten Mal!");

void LadeArtikel()
{
    string pfad = Path.Combine(
        AppContext.BaseDirectory, "daten", "artikel.csv");
    try
    {
        Artikelimport import = new(protokoll);
        foreach (Artikel artikel in import.Lade(pfad))
        {
            lager.VersucheHinzufuegen(artikel);
        }
    }
    catch (IOException fehler)
    {
        // Ohne Artikelliste kann man weiterarbeiten, nur mühsamer.
        protokoll.LogError(fehler, "{Pfad} ist nicht lesbar", pfad);
        Console.WriteLine("Artikelliste nicht lesbar, Lager ist leer.");
    }
}
