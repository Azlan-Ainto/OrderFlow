# Aufträge stornieren

Wunsch von Frau Sommer: „Die Bäckerei Yilmaz hat abgesagt. Wie werde
ich den Auftrag wieder los?“

## Regeln

1. Ein stornierter Auftrag bleibt in der Liste und ist als storniert
   erkennbar, mit Datum. Seine Nummer wird nie neu vergeben.
2. Lagerware kommt zurück in den Bestand. Arbeitszeit hat keinen.
3. Ein Auftrag lässt sich nur einmal stornieren.
4. Er zählt nicht mehr für den Treuebonus. Preise und Rabatte anderer
   Aufträge ändern sich dadurch nicht.
5. In den Auswertungen kommt er nicht mehr vor.

## Nicht dabei

Einzelne Positionen stornieren, Rechnungen, Erstattungen.

## Aufgaben

| Nr. | Wo | Was | Fertig, wenn |
| --- | --- | --- | --- |
| 1 | Core | `Auftrag.Storniere`, `Artikel.NimmZurueck` | Tests zu Regel 2 und 3 grün |
| 2 | Core | Auswertungen ohne stornierte Aufträge | Test zu Regel 5 grün |
| 3 | Core | `Auftragsverwaltung.StorniereAsync`, Vertrag erweitern | Test zu Regel 4 grün |
| 4 | Daten | Repositorys, Migration | Test zu Regel 1 grün, alte Aufträge gelten weiter |
| 5 | Konsole | Menüpunkt mit Rückfrage, Hinweis in der Anzeige | von Hand ausprobiert |
