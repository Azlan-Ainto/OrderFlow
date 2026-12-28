# Aufgabe 10.2: Was darf die Konsole?

| Zeile in `OrderFlow.Konsole` | Übersetzt? | Warum |
| --- | --- | --- |
| `new Mengenrabatt()` | ja | Klasse und Konstruktor sind öffentlich. |
| `new Rabattstufe(10, 0.02m)` | nein, CS0122 | `Rabattstufe` steht ohne `public` da und ist deshalb `internal`. |
| `lagerartikel.Bestand = 5` | nein, CS0200 | Lesen darf jeder, setzen nur die Klasse selbst. Aus einem anderen Projekt sieht der Compiler den privaten Setter gar nicht und meldet deshalb „schreibgeschützt“. |
| `lagerartikel.BucheZugang(5)` | ja | Das ist der vorgesehene Weg. |
| `artikelNachNummer.Clear()` | nein, CS0103 | Das Feld ist privat, von außen kennt niemand diesen Namen. |

In `OrderFlow.Core` ändert sich nur die zweite Zeile: Dort ist `Rabattstufe` sichtbar.
