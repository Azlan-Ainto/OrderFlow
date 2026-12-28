# Aufgabe 16.3: Stornofrist

## Zuerst der Test

In `AuftragTests.cs`:

```csharp
[Fact]
public void Am_vierzehnten_Tag_geht_Stornieren_noch()
{
    Auftrag auftrag = new(Testdaten.NeuerKunde(), Heute);

    auftrag.Storniere(Heute.AddDays(14));

    Assert.True(auftrag.IstStorniert);
}

[Fact]
public void Am_fuenfzehnten_Tag_ist_es_zu_spaet()
{
    Lagerartikel artikel = Testdaten.NeuerArtikel(bestand: 100);
    Auftrag auftrag = new(Testdaten.NeuerKunde(), Heute);
    auftrag.FuegeHinzu(artikel, 30);

    Assert.Throws<GeschaeftsregelException>(
        () => auftrag.Storniere(Heute.AddDays(15)));

    Assert.False(auftrag.IstStorniert);
    Assert.Equal(70, artikel.Bestand);
}
```

Der zweite Test ist rot, der erste schon grün. Er ist trotzdem wichtig:
Er verhindert, dass aus `>` versehentlich `>=` wird.

## Dann der Code

In `Auftrag.cs` kommt eine Konstante dazu:

```csharp
const int StornofristInTagen = 14;
```

und in `Storniere` eine zweite Prüfung, vor der ersten Änderung:

```csharp
if (datum > Datum.AddDays(StornofristInTagen))
{
    throw new GeschaeftsregelException(
        $"Auftrag {Auftragsnummer} ist zu alt zum Stornieren.");
}
```

## Worauf du beim Prüfen achtest

- Steht die Prüfung **vor** `StorniertAm = datum`?
- Ist die 14 benannt?
- Kommt das Datum als Parameter herein, oder holt sich die Methode die
  Uhrzeit selbst?
