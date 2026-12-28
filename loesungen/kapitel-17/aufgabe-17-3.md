# Aufgabe 17.3: Zwei Oberflächen, ein Kern

| Stelle | Gehört wohin? | Warum? |
| --- | --- | --- |
| „Es gibt nur 5 Stück.“ in roter Schrift | Seite | Farbe ist Darstellung. |
| Mehr als vorhanden lässt sich nicht buchen | Kern | gilt in jeder Oberfläche |
| Der Knopf ist grau, solange keine Menge eingetragen ist | ViewModel | hängt am Zustand der Seite, nicht am Betrieb |
| Stammkunden bekommen 3 % Treuebonus | Kern | eine Regel von Frau Sommer |
| Nach dem Buchen erscheint wieder die Liste | ViewModel | Ablauf auf dem Bildschirm |
| Die Datenbank liegt im App-Ordner | `MauiProgram.cs` | Zusammenbau, wie in der `Program.cs` |

Die Probe aus Kapitel 10 hilft auch hier: Würde sich die Zeile ändern,
wenn aus der App wieder eine Konsole wird? Wenn nein, gehört sie in den
Kern.
