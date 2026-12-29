# OrderFlow, Kapitel 14: Entity Framework Core

Quellcode zum Buch **„OrderFlow: Programmieren mit C#, .NET 10 und Visual Studio 2026“** von Azlan Ainto.

OrderFlow speichert dauerhaft in einer SQLite-Datenbank.

[Diesen Code als ZIP laden](https://github.com/Azlan-Ainto/OrderFlow/archive/refs/heads/kapitel-14.zip) · [Alle Kapitel](https://github.com/Azlan-Ainto/OrderFlow)

## Code öffnen

1. Klicke mit der rechten Maustaste auf die ZIP-Datei und wähle **Alle extrahieren**. Öffne das Projekt nie direkt aus der ZIP-Datei.
2. Öffne den ausgepackten Ordner und doppelklicke auf `OrderFlow.slnx`.
3. Starte das Programm in Visual Studio 2026 mit **F5**.

Startet das falsche Projekt, klicke mit der rechten Maustaste auf `OrderFlow.Konsole` und wähle **Als Startprojekt festlegen**.

Der Code ist deine Vorlage zum Nachsehen. Am meisten lernst du, wenn du dein eigenes OrderFlow selbst abtippst.

## Lösungen der Übungen

Die Lösungen liegen im Ordner `loesungen/kapitel-14`, jede in einer einzelnen Datei. Öffne in Visual Studio mit **Ansicht** und **Terminal** ein Terminal und starte sie aus dem Hauptordner, zum Beispiel:

    dotnet run loesungen/kapitel-14/aufgabe-14-1.cs

Starte OrderFlow vorher einmal mit **F5**. Dabei entsteht die Datenbank, die diese Lösung braucht.

## Gut zu wissen

- **Tests:** Alle Tests startest du im Test-Explorer oder im Terminal mit `dotnet test`.
- **Datenbank:** Beim ersten Start entsteht die Datei `daten/orderflow.db` im Ausgabeordner. Lösche sie, wenn du von vorn beginnen möchtest.
- **Eigene Abfragen:** In `werkzeuge/ausprobieren.cs` ist Platz für deine Versuche.

## Fehler gefunden?

Schreib mir eine E-Mail. Die Adresse steht im Impressum des Buchs.

## Lizenz

Der Code steht unter der [MIT-Lizenz](LICENSE).
