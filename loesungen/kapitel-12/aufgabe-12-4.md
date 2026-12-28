# Aufgabe 12.4: Sabotage

| Änderung | Rote Tests |
| --- | --- |
| `Mengenrabatt`: `>=` wird zu `>` | drei Zeilen in `MengenrabattTests` und beide in `KundeTests`, denn dort steht die Menge genau auf der Grenze |
| `Lagerartikel.Entnehme`: `>` wird zu `>=` | `Der_ganze_Bestand_darf_entnommen_werden` |
| `Preisrechner`: `AwayFromZero` wird zu `ToEven` | `Steuer_wird_auf_ganze_Cent_gerundet` mit 1,50 € |
| `Auswertung.ErmittleTopKunden`: `OrderByDescending` wird zu `OrderBy` | `Der_umsatzstaerkste_Kunde_steht_oben` |
| `Auftragsverwaltung.NimmAn`: `kunden.Aktualisiere(…)` gelöscht | **keiner** |

Die letzte Zeile ist die Lücke. Alle Tests der Auftragsverwaltung benutzen `KundenRepositoryImSpeicher`, und dort bewirkt `Aktualisiere` nichts. Mit `--kunden-datei` ginge nach jedem Neustart die Zahl der Aufträge verloren, und niemand würde je Stammkunde.

Dieser Test in `KundenRepositoryInDateiTests` schließt die Lücke:

```csharp
[Fact]
public void Ein_angenommener_Auftrag_uebersteht_den_Neustart()
{
    IKundenRepository kunden = Erstelle();
    Kunde kunde = Testdaten.NeuerKunde();
    kunden.FuegeHinzu(kunde);
    Auftragsverwaltung verwaltung = new(
        new AuftragRepositoryImSpeicher(), kunden,
        new ArtikelRepositoryImSpeicher(), TimeProvider.System,
        NullLogger<Auftragsverwaltung>.Instance);
    Auftrag auftrag = verwaltung.Beginne(kunde);
    auftrag.FuegeHinzu(Testdaten.NeuerArtikel(), 1);

    verwaltung.NimmAn(auftrag);

    Assert.Equal(1, Erstelle().Finde(kunde.Kundennummer)!.AnzahlAuftraege);
}
```

Oben in der Datei fehlt dann noch `using Microsoft.Extensions.Logging.Abstractions;`.
