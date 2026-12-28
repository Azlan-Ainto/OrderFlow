# Aufgabe 16.2: Nachbestellen

Eine mögliche Lösung. Deine Fragen und Aufgaben dürfen anders aussehen.

## Fragen an Frau Sommer

1. Hat jeder Artikel genau einen Lieferanten oder mehrere?
2. Brauchen wir Einkaufspreise? Ändern sie sich?
3. Wann steigt der Bestand: beim Bestellen oder wenn die Ware da ist?
4. Kommt es vor, dass nur ein Teil geliefert wird?
5. Soll OrderFlow Mengen vorschlagen? Bis zu welchem Bestand?
6. Verschickt OrderFlow die Bestellung, oder ruft weiterhin jemand an?

## Zerlegung

Angenommen, die Antworten sind: ein Lieferant je Artikel, keine
Einkaufspreise, der Bestand steigt bei Lieferung, keine Teillieferungen,
Vorschlag bis zum doppelten Mindestbestand, bestellt wird am Telefon.

| Nr. | Wo | Was | Fertig, wenn |
| --- | --- | --- | --- |
| 1 | Core | `Lieferant`, Zuordnung am `Lagerartikel` | ein Artikel kennt seinen Lieferanten |
| 2 | Core | `Bestellung` mit Datum, Positionen und Liefertag | zweimal liefern wird abgelehnt |
| 3 | Core | Vorschlag aus den kritischen Beständen | Bestand 5, Mindestbestand 10 ergibt 15 Stück |
| 4 | Core | Wareneingang bucht den Zugang | Bestand stimmt nach der Lieferung |
| 5 | Daten | Repositorys, Konfiguration, Migration | alte Datenbank lässt sich weiter öffnen |
| 6 | Konsole | drei Menüpunkte | von Hand ausprobiert |

Die Aufgaben 1 bis 4 kommen ganz ohne Datenbank und Bildschirm aus. Sie
lassen sich mit Tests prüfen, bevor es Tabellen oder Menüpunkte gibt.
