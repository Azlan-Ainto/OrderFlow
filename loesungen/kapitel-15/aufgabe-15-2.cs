// Aufgabe 15.2: Drei Lieferanten gleichzeitig fragen
using System.Diagnostics;

Stopwatch uhr = Stopwatch.StartNew();

// ToArray startet alle drei Anfragen, ohne auf eine zu warten.
Task<Angebot>[] anfragen =
[
    FrageAsync("Kabel und Co.", 28.90m, 300),
    FrageAsync("Lichthaus Nord", 27.50m, 500),
    FrageAsync("Elektro Süd", 31.00m, 200)
];
Angebot[] angebote = await Task.WhenAll(anfragen);

Angebot bestes = angebote.MinBy(angebot => angebot.Preis)!;
Console.WriteLine($"{bestes.Lieferant}: {bestes.Preis}");

// Nacheinander wären es mindestens 1000 Millisekunden.
Console.WriteLine($"Unter einer Sekunde: {uhr.ElapsedMilliseconds < 1000}");

// Steht für eine echte Anfrage über das Internet
async Task<Angebot> FrageAsync(string lieferant, decimal preis, int ms)
{
    await Task.Delay(ms);
    return new Angebot(lieferant, preis);
}

record Angebot(string Lieferant, decimal Preis);
