#:project ../OrderFlow.Daten/OrderFlow.Daten.csproj
#:property PublishAot=false

// Ein Platz für eigene Abfragen. Öffnet die Datenbank, die OrderFlow
// beim ersten Start angelegt hat. Start aus dem Hauptordner:
//
//   dotnet run werkzeuge/ausprobieren.cs
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Core;
using OrderFlow.Daten;

CultureInfo.CurrentCulture = new CultureInfo("de-DE");

using OrderFlowKontext kontext = NeuerKontext();

// Ab hier gehört die Datei dir.
var hagener = kontext.Kunden
    .Where(kunde => kunde.Adresse.Ort == "Hagen")
    .OrderBy(kunde => kunde.Name);

Console.WriteLine(hagener.ToQueryString());
Console.WriteLine();
foreach (Kunde kunde in hagener)
{
    Console.WriteLine(kunde);
}

static OrderFlowKontext NeuerKontext() => new(
    new DbContextOptionsBuilder<OrderFlowKontext>()
        .UseSqlite("Data Source=OrderFlow.Konsole/bin/Debug/net10.0/" +
            "daten/orderflow.db").Options);
