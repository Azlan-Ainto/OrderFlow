// Aufgabe 9.1: Fünf Fragen an die Zeiterfassung
Einsatz[] einsaetze =
[
    new("Mara", "Hagen", 4.5m),
    new("Jonas", "Essen", 8.0m),
    new("Mara", "Dortmund", 2.0m),
    new("Selin", "Hagen", 6.5m),
    new("Jonas", "Hagen", 3.0m)
];

// 1. Wie viele Stunden waren es insgesamt?
Console.WriteLine(einsaetze.Sum(e => e.Stunden));

// 2. Welche Orte wurden besucht, jeder nur einmal, alphabetisch?
Console.WriteLine(string.Join(", ",
    einsaetze.Select(e => e.Ort).Distinct().Order()));

// 3. Welcher Einsatz war der längste?
Console.WriteLine(einsaetze.MaxBy(e => e.Stunden));

// 4. War jemand länger als acht Stunden unterwegs?
Console.WriteLine(einsaetze.Any(e => e.Stunden > 8));

// 5. Wie viele Stunden hat jede Person gearbeitet, die meisten zuerst?
var stundenProPerson = einsaetze
    .GroupBy(e => e.Name)
    .Select(g => new { Name = g.Key, Stunden = g.Sum(e => e.Stunden) })
    .OrderByDescending(zeile => zeile.Stunden);

foreach (var zeile in stundenProPerson)
{
    Console.WriteLine($"{zeile.Name}: {zeile.Stunden}");
}

record Einsatz(string Name, string Ort, decimal Stunden);
