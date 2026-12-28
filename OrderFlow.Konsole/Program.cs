// OrderFlow – Kapitel 9: Auswertungen mit LINQ
using System.Globalization;
using System.Text;
using Microsoft.Extensions.Logging;
using OrderFlow.Konsole;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

using ILoggerFactory protokolle = Protokollierung.Erstelle();
ILogger protokoll = protokolle.CreateLogger("OrderFlow");
protokoll.LogInformation("OrderFlow gestartet");

Lager lager = new();
Kundenkartei kunden = new();
List<Auftrag> auftraege = [];

LadeArtikel();
Beispieldaten.FuelleKunden(kunden);
Beispieldaten.FuelleAuftraege(lager, kunden, auftraege);

Hauptmenue hauptmenue = new(lager, kunden, auftraege, protokoll);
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
