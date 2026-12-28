// OrderFlow – Kapitel 14: Datenbank mit Entity Framework Core
using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrderFlow.Core;
using OrderFlow.Daten;
using OrderFlow.Konsole;
using Serilog;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

string datenordner = Path.Combine(AppContext.BaseDirectory, "daten");
string datenbank = Path.Combine(datenordner, "orderflow.db");

// 1. Anmelden: Wer erfüllt welchen Vertrag?
ServiceCollection dienste = new();
dienste.AddLogging(protokolle => protokolle.AddSerilog(
    Protokollierung.ErstelleDateiausgabe(), dispose: true));
dienste.AddSingleton(TimeProvider.System);

dienste.AddDbContext<OrderFlowKontext>(optionen =>
    optionen.UseSqlite($"Data Source={datenbank}"));
dienste.AddScoped<IArtikelRepository, ArtikelRepositoryInDatenbank>();
dienste.AddScoped<IKundenRepository, KundenRepositoryInDatenbank>();
dienste.AddScoped<IAuftragRepository, AuftragRepositoryInDatenbank>();

dienste.AddScoped<Auftragsverwaltung>();
dienste.AddScoped<Artikelimport>();
dienste.AddScoped<Beispieldaten>();
dienste.AddScoped<Ersteinrichtung>();
dienste.AddScoped<Menuebefehle>();
dienste.AddSingleton<Hauptmenue>();

// 2. Bauen: Fehlende Anmeldungen und falsche Lebensdauern fallen hier
// auf und nicht erst später.
using ServiceProvider anbieter = dienste.BuildServiceProvider(
    new ServiceProviderOptions
    {
        ValidateOnBuild = true,
        ValidateScopes = true
    });

// 3. Starten
var protokoll = anbieter.GetRequiredService<ILogger<Program>>();
protokoll.LogInformation("OrderFlow gestartet");

using (IServiceScope start = anbieter.CreateScope())
{
    IServiceProvider dienst = start.ServiceProvider;
    dienst.GetRequiredService<OrderFlowKontext>().Database.Migrate();
    dienst.GetRequiredService<Ersteinrichtung>()
        .FuehreAus(Path.Combine(datenordner, "artikel.csv"));
}

anbieter.GetRequiredService<Hauptmenue>().Starte();

protokoll.LogInformation("OrderFlow beendet");
Console.WriteLine("Bis zum nächsten Mal!");
