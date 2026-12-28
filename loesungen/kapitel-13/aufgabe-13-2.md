# Aufgabe 13.2: Vorhersage

| Abfrage | Ergebnis | Warum |
| --- | --- | --- |
| 1 | 7 | `COUNT(*)` zählt Zeilen. |
| 2 | 6 | `COUNT(Bestand)` überspringt `NULL`, und die Montagestunde hat keinen Bestand. |
| 3 | 0 | Ein Vergleich mit `NULL` ergibt nie wahr. |
| 4 | 1 | `IS NULL` ist die richtige Frage. |
| 5 | 6 | Jeder Kunde trifft auf alle Kunden aus demselben Ort, auch auf sich selbst. |

Bei Abfrage 5 wohnen Berg und Rosenow beide in Hagen und finden sich gegenseitig: Das sind 2 × 2 Zeilen. Dazu kommen Yilmaz und Lindner mit je einer Zeile, macht 6.
