// Aufgabe 8.4: Warnungen im Protokoll zählen
string[] protokoll =
[
    "08:12:31 [INF] OrderFlow gestartet",
    "08:12:31 [WRN] artikel.csv, Zeile 7 übersprungen: 5 Felder erwartet",
    "08:12:31 [INF] 4 Artikel aus artikel.csv geladen",
    "08:15:02 [WRN] Fehlmenge A-1003: 8 statt 20",
    "08:20:44 [INF] OrderFlow beendet"
];

Dictionary<string, int> anzahlNachStufe = [];

foreach (string zeile in protokoll)
{
    // Die Stufe steht immer an derselben Stelle: nach Uhrzeit,
    // Leerzeichen und eckiger Klammer.
    string stufe = zeile.Substring(10, 3);
    anzahlNachStufe[stufe] =
        anzahlNachStufe.GetValueOrDefault(stufe) + 1;
}

foreach ((string stufe, int anzahl) in anzahlNachStufe)
{
    Console.WriteLine($"{stufe}: {anzahl}");
}
