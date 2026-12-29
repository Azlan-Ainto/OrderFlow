# OrderFlow

Quellcode zum Buch **„OrderFlow: Programmieren mit C#, .NET 10 und Visual Studio 2026“** von Azlan Ainto.

OrderFlow ist eine kleine Kunden-, Lager- und Auftragsverwaltung. Sie beginnt als Konsolenprogramm mit wenigen Zeilen und wächst Kapitel für Kapitel zu einer getesteten Datenbankanwendung.

## Code herunterladen

Zu jedem Kapitel gibt es das vollständige Programm, so wie es am Ende des Kapitels aussieht. Ein Klick auf **ZIP laden** genügt, ein Konto brauchst du nicht.

| Kapitel | Das kann OrderFlow danach | Download |
| --- | --- | --- |
| **1. Startklar** | Erstes Programm und Projektmappe | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-01.zip) |
| **2. Daten und Logik** | Artikel erfassen, Bruttosumme berechnen | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-02.zip) |
| **3. Ablaufsteuerung** | Menü, Preisstaffel, Lagerbewegungen | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-03.zip) |
| **4. Methoden und Debugging** | Aufgeteilt in Methoden und eigene Dateien | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-04.zip) |
| **4. Fehlersuche** | Kapitel 4 mit zwei eingebauten Fehlern zum Üben | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-04-fehlersuche.zip) |
| **5. Klassen und Objekte** | Artikel, Kunde und Auftrag als Klassen | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-05.zip) |
| **6. Collections und Generics** | Lager, Kundenkartei, Aufträge mit mehreren Positionen | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-06.zip) |
| **7. OOP für Fortgeschrittene** | Ware und Dienstleistungen, austauschbare Rabattregeln | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-07.zip) |
| **8. Fehlerbehandlung und Logging** | Artikelimport aus CSV, eigene Ausnahmen, Protokoll | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-08.zip) |
| **9. Modernes C# mit LINQ** | Umsätze, Top-Kunden und knappe Bestände | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-09.zip) |
| **10. Die Klassenbibliothek** | Geschäftslogik in `OrderFlow.Core` | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-10.zip) |
| **11. Dependency Injection** | Austauschbare Datenspeicher in `OrderFlow.Daten` | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-11.zip) |
| **12. Automatisierte Tests** | Tests mit xUnit in `OrderFlow.Tests` | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-12.zip) |
| **13. Relationale Datenbanken und SQL** | Tabellen, Beispieldaten und eine kleine SQL-Konsole | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-13.zip) |
| **14. Entity Framework Core** | SQLite-Datenbank und Migrationen | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-14.zip) |
| **15. Async und Await** | Datenzugriff mit `async` und `await` | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-15.zip) |
| **16. KI-Workflow in der Praxis** | Aufträge stornieren, Kunden suchen, Regeln für KI-Werkzeuge | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-16.zip) |
| **17. Brücke zu Band 2** | Erstes ViewModel und Vorschau auf die App | [ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-17.zip) |

## Code öffnen

1. Klicke mit der rechten Maustaste auf die ZIP-Datei und wähle **Alle extrahieren**. Öffne das Projekt nie direkt aus der ZIP-Datei.
2. Öffne den ausgepackten Ordner und doppelklicke auf `OrderFlow.slnx`.
3. Starte das Programm in Visual Studio 2026 mit **F5**.

Ab Kapitel 10 gibt es mehrere Projekte. Startet das falsche, klicke mit der rechten Maustaste auf `OrderFlow.Konsole` und wähle **Als Startprojekt festlegen**.

Der Code ist deine Vorlage zum Nachsehen. Am meisten lernst du, wenn du dein eigenes OrderFlow selbst abtippst.

## Lösungen der Übungen

Die Lösungen liegen im Ordner `loesungen`, jede in einer einzelnen Datei. Öffne in Visual Studio mit **Ansicht** und **Terminal** ein Terminal und starte sie aus dem Hauptordner, zum Beispiel:

    dotnet run loesungen/kapitel-02/aufgabe-2-1.cs

Nimm immer den Code des Kapitels, zu dem die Übung gehört. Ab Kapitel 10 bauen viele Lösungen darauf auf.

## Gut zu wissen

- **Tests:** Ab Kapitel 12 startest du alle Tests im Test-Explorer oder im Terminal mit `dotnet test`.
- **Datenbank:** Ab Kapitel 14 legt OrderFlow beim ersten Start die Datei `daten/orderflow.db` im Ausgabeordner an. Lösche sie, wenn du von vorn beginnen möchtest.
- **App:** Der Ordner `ausblick` im Code zu Kapitel 17 enthält eine kleine Vorschau auf Band 2. Wie du sie startest, steht in `ausblick/README.md`.

## Fehler gefunden?

Schreib mir eine E-Mail. Die Adresse steht im Impressum des Buchs.

## Lizenz

Der Code steht unter der [MIT-Lizenz](LICENSE). Du darfst ihn benutzen, ändern und weitergeben.
