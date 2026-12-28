# OrderFlow

Kunden-, Lager- und Auftragsverwaltung für einen kleinen Betrieb.
C#, .NET 10, EF Core 10 mit SQLite, xUnit.
Namen, Kommentare und Meldungen sind deutsch, Namen ohne Umlaute.

## Aufbau

- `OrderFlow.Core`: Geschäftsregeln und Verträge (`I...Repository`).
  Kein `Console`, kein EF Core, keine Dateipfade. Die Uhrzeit kommt
  nur über `TimeProvider`.
- `OrderFlow.Daten`: erfüllt die Verträge, im Arbeitsspeicher und mit
  EF Core. Tabellen werden im Ordner `Konfiguration` beschrieben, nie
  mit Attributen in den Klassen des Kerns.
- `OrderFlow.Konsole`: Ein- und Ausgabe. Enthält keine Regeln.
- `OrderFlow.Tests`: xUnit. Testnamen sind lesbare Aussagen.

Verweise zeigen immer zum Kern, nie vom Kern weg.

## Regeln

- Geldbeträge sind `decimal`. Gerundet wird nur im `Preisrechner`.
- Verletzt jemand eine Regel des Betriebs, gibt es eine
  `GeschaeftsregelException`. Erst prüfen, dann ändern.
- Datenzugriff mit `async` und `await`. Kein `.Result`, kein `.Wait()`,
  kein `async void`.
- Kein SQL aus zusammengesetzten Texten.
- Neue NuGet-Pakete nur nach Rückfrage.

## Befehle

- Bauen: `dotnet build`
- Testen: `dotnet test`

## Fertig heißt

- `dotnet build` meldet keine Warnung, `dotnet test` ist grün.
- Jede neue Regel hat einen Test.
- Vorhandene Tests und Migrationen sind unverändert. Hältst du einen
  Test für falsch, sag es, statt ihn anzupassen.
- Geändert ist nur, was zur Aufgabe gehört.

## Nicht ohne Auftrag

Migrationen erzeugen, Datenbankdateien ändern, `git commit`,
`git push`.
