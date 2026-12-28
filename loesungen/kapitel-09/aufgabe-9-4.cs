// Aufgabe 9.4: Protokoll auswerten, diesmal mit LINQ
string[] protokoll =
[
    "08:12:31 [INF] OrderFlow gestartet",
    "08:12:31 [WRN] artikel.csv, Zeile 5 übersprungen",
    "08:12:31 [WRN] artikel.csv, Zeile 6 übersprungen",
    "08:15:02 [WRN] Fehlmenge A-1003: 8 statt 20",
    "08:20:44 [INF] OrderFlow beendet"
];

// Lang: gruppieren und dann jede Gruppe zählen
var mitGroupBy = protokoll
    .GroupBy(zeile => zeile.Substring(10, 3))
    .Select(gruppe => $"{gruppe.Key}: {gruppe.Count()}");
Console.WriteLine(string.Join(", ", mitGroupBy));

// Kurz: CountBy liefert Schlüssel und Anzahl als Paar
foreach ((string stufe, int anzahl) in
    protokoll.CountBy(zeile => zeile.Substring(10, 3)))
{
    Console.WriteLine($"{stufe}: {anzahl}");
}
