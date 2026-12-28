# OrderFlow

Quellcode zum Buch **„OrderFlow: Programmieren mit C#, .NET 10 und Visual Studio 2026“** von Azlan Ainto.

OrderFlow ist eine kleine Kunden-, Lager- und Auftragsverwaltung. Sie beginnt als Konsolenprogramm mit wenigen Zeilen und wächst Kapitel für Kapitel zu einer getesteten Datenbankanwendung.

## Ein Branch pro Kapitel

| Branch | Stand |
| --- | --- |
| `kapitel-01` | Erstes Programm, Projektmappe, Git |
| `kapitel-02` | Artikel erfassen, Bruttosumme berechnen |
| `kapitel-03` | Menü, Preisstaffel, Lagerbewegungen |
| `kapitel-04` | Aufgeteilt in Methoden und eigene Dateien |
| `kapitel-04-fehlersuche` | Kapitel 4 mit zwei eingebauten Fehlern für die Debugger-Übung |
| `kapitel-05` | Artikel, Kunde und Auftrag als Klassen |
| `kapitel-06` | Lager und Kundenkartei, Aufträge mit mehreren Positionen |
| `kapitel-07` | Ware und Dienstleistungen, austauschbare Rabattregeln |
| `kapitel-08` | Artikelimport aus CSV, eigene Ausnahmen, Protokoll |
| `kapitel-09` | Umsätze, Top-Kunden und knappe Bestände mit LINQ |
| `kapitel-10` | Geschäftslogik in der Klassenbibliothek `OrderFlow.Core` |
| `kapitel-11` | Austauschbare Datenspeicher in `OrderFlow.Daten`, Dependency Injection |
| `kapitel-12` | Automatisierte Tests mit xUnit in `OrderFlow.Tests` |
| `kapitel-13` | Tabellen und Beispieldaten in SQL, eine kleine SQL-Konsole |
| `kapitel-14` | SQLite-Datenbank mit Entity Framework Core und Migrationen |
| `kapitel-15` | Datenzugriff mit `async` und `await` |
| `kapitel-16` | Aufträge stornieren, Kunden suchen, Projektregeln für KI-Werkzeuge |
| `kapitel-17` | Erstes ViewModel mit Tests, Vorschau auf die .NET-MAUI-App |

`main` enthält immer den Stand des letzten fertigen Kapitels.

Den Unterschied zwischen zwei Kapiteln zeigt GitHub hier:
`https://github.com/Azlan-Ainto/OrderFlow/compare/kapitel-02...kapitel-03`

## Starten

Voraussetzung ist das .NET 10 SDK.

    dotnet run --project OrderFlow.Konsole

In Visual Studio 2026: `OrderFlow.slnx` öffnen und **F5** drücken. Ab `kapitel-10` gibt es mehrere Projekte. Startet das falsche, `OrderFlow.Konsole` mit der rechten Maustaste anklicken und **Als Startprojekt festlegen** wählen.

Ab `kapitel-12` laufen alle Tests mit:

    dotnet test

## Aufbau ab Kapitel 12

| Projekt | Aufgabe |
| --- | --- |
| `OrderFlow.Core` | Geschäftslogik. Kennt weder Bildschirm noch Datenspeicher. |
| `OrderFlow.Daten` | Datenspeicher, die die Verträge aus `OrderFlow.Core` erfüllen |
| `OrderFlow.Konsole` | Menü, Ein- und Ausgabe, Zusammenbau |
| `OrderFlow.Tests` | Automatisierte Tests |
| `OrderFlow.ViewModels` | Ab `kapitel-17`: was eine App-Seite zeigt und kann |

## Lösungen der Übungen

Die Lösungen liegen im Ordner `loesungen`, jede in einer einzelnen Datei. Start aus dem Hauptordner:

    dotnet run loesungen/kapitel-02/aufgabe-2-1.cs

Ab Kapitel 10 benutzen viele Lösungen die Projekte von OrderFlow. Wechsle dafür zuerst auf den Branch des Kapitels, zum Beispiel `kapitel-11`.

## Arbeiten mit KI-Werkzeugen

Ab `kapitel-16` stehen in `AGENTS.md` die Regeln des Projekts. Viele Werkzeuge lesen die Datei von selbst. Im Ordner `aufgaben` liegt die Beschreibung der Funktion, die in Kapitel 16 entsteht.

## Vorschau auf Band 2

Der Ordner `ausblick` (ab `kapitel-17`) enthält eine kleine .NET-MAUI-App. Sie gehört nicht zur Projektmappe `OrderFlow.slnx`, damit sich OrderFlow auch ohne den MAUI-Workload bauen lässt. Wie du sie startest, steht in `ausblick/README.md`.

## Datenbank

Ab `kapitel-14` legt OrderFlow beim ersten Start die Datei `daten/orderflow.db` im Ausgabeordner an. Zum Zurücksetzen genügt es, sie zu löschen.

Neue Migration nach einer Änderung am Modell:

    dotnet tool restore
    dotnet ef migrations add NameDerAenderung --project OrderFlow.Daten

Im Ordner `werkzeuge` liegen eine SQL-Konsole (`sql.cs`, ab `kapitel-13`) und ein Platz für eigene LINQ-Abfragen (`ausprobieren.cs`, `kapitel-14`).
