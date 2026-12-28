# Aufgabe 14.2: Vorhersage

Die Ausgabe ist 39,90 €, 45,00 € und 39,90 €.

1. Beim Laden steht der alte Preis im Objekt.
2. `AenderePreis` ändert das Objekt im Arbeitsspeicher. Es ist dasselbe Objekt, das der erste Kontext verfolgt, also zeigt er den neuen Preis.
3. Der zweite Kontext fragt die Datenbank. Dort steht noch der alte Preis, denn niemand hat `Sichere` oder `SaveChanges` aufgerufen.

Mit `kontext.Sichere()` vor dem Öffnen des zweiten Kontexts erscheint auch dort 45,00 €.
