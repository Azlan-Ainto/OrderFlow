// OrderFlow – Kapitel 13: Relationale Datenbanken und SQL
using System.Globalization;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrderFlow.Core;
using OrderFlow.Daten;
using OrderFlow.Konsole;
using Serilog;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

string datenordner = Path.Combine(AppContext.BaseDirectory, "daten");

// 1. Anmelden: Wer erfüllt welchen Vertrag?
ServiceCollection dienste = new();
dienste.AddLogging(protokolle => protokolle.AddSerilog(
    Protokollierung.ErstelleDateiausgabe(), dispose: true));
dienste.AddSingleton(TimeProvider.System);

dienste.AddSingleton<IArtikelRepository, ArtikelRepositoryImSpeicher>();
dienste.AddSingleton<IAuftragRepository, AuftragRepositoryImSpeicher>();
if (args.Contains("--kunden-datei"))
{
    dienste.AddSingleton<IKundenRepository>(_ =>
        new KundenRepositoryInDatei(
            Path.Combine(datenordner, "kunden.json")));
}
else
{
    dienste.AddSingleton<IKundenRepository, KundenRepositoryImSpeicher>();
}

dienste.AddSingleton<Auftragsverwaltung>();
dienste.AddSingleton<Artikelimport>();
dienste.AddSingleton<Beispieldaten>();
dienste.AddSingleton<Hauptmenue>();

// 2. Bauen: Fehlt eine Anmeldung, scheitert es hier und nicht später.
using ServiceProvider anbieter = dienste.BuildServiceProvider(
    new ServiceProviderOptions { ValidateOnBuild = true });

// 3. Starten
var protokoll = anbieter.GetRequiredService<ILogger<Program>>();
protokoll.LogInformation("OrderFlow gestartet");

LadeArtikel();
anbieter.GetRequiredService<Beispieldaten>().FuelleWennLeer();
anbieter.GetRequiredService<Hauptmenue>().Starte();

protokoll.LogInformation("OrderFlow beendet");
Console.WriteLine("Bis zum nächsten Mal!");

void LadeArtikel()
{
    string pfad = Path.Combine(datenordner, "artikel.csv");
    try
    {
        var import = anbieter.GetRequiredService<Artikelimport>();
        var sortiment = anbieter.GetRequiredService<IArtikelRepository>();
        foreach (Artikel artikel in import.Lade(pfad))
        {
            sortiment.VersucheHinzufuegen(artikel);
        }
    }
    catch (IOException fehler)
    {
        // Ohne Artikelliste kann man weiterarbeiten, nur mühsamer.
        protokoll.LogError(fehler, "{Pfad} ist nicht lesbar", pfad);
        Console.WriteLine("Artikelliste nicht lesbar, Lager ist leer.");
    }
}
