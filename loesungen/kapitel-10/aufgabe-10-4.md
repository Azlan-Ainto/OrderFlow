# Aufgabe 10.4: Kern oder Oberfläche?

| Aufgabe | Gehört in | Begründung |
| --- | --- | --- |
| Rabatt ab 250 Stück ergänzen | Kern | Geschäftsregel, gilt überall |
| Beträge rechtsbündig ausgeben | Oberfläche | nur Darstellung |
| „Bitte eine Zahl eingeben“ anzeigen | Oberfläche | Gespräch mit dem Benutzer |
| Prüfen, ob eine Kundennummer existiert | Kern | jede Oberfläche braucht dieselbe Antwort |
| Fragen „Wirklich löschen? (j/n)“ | Oberfläche | eine App zeigt stattdessen zwei Knöpfe |
| Mahngebühr nach 30 Tagen berechnen | Kern | Geschäftsregel |
| Knappe Bestände rot färben | Oberfläche | Farbe ist Darstellung |
| Entscheiden, was „knapp“ heißt | Kern | `Lagerartikel.IstKnapp` |

Die letzten beiden Zeilen gehören zusammen: Der Kern beantwortet die Frage, die Oberfläche macht die Antwort sichtbar.
