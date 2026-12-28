# Aufgabe 15.3: Vier Fehler

| Zeile | Problem | Richtig |
| --- | --- | --- |
| 1 | Das `await` fehlt. Die Methode läuft weiter, bevor gespeichert ist, und eine Ausnahme geht verloren. | `await kunden.FuegeHinzuAsync(kunde);` |
| 2 | `.Result` blockiert den Thread. In einer App mit Oberfläche bleibt sie stehen, im schlimmsten Fall für immer. | `Kunde? kunde = await kunden.FindeAsync(10001);` |
| 3 | `async void` lässt sich nicht abwarten, und eine Ausnahme darin beendet das Programm. | `async Task SpeichereAsync() { … }` |
| 4 | Beide Abfragen laufen gleichzeitig über denselben Kontext. Das erlaubt EF Core nicht. Bei einer Server-Datenbank löst es eine `InvalidOperationException` aus, bei SQLite fällt es oft nicht auf. | nacheinander mit zwei `await`, oder jede Abfrage bekommt einen eigenen Kontext |
