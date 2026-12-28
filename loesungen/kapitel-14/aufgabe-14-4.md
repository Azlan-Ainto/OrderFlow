# Aufgabe 14.4: Einen Auftrag finden

Der Vertrag in `IAuftragRepository.cs`:

```csharp
// Liefert null, wenn es die Nummer nicht gibt.
Auftrag? Finde(int auftragsnummer);
```

In `AuftragRepositoryImSpeicher.cs`:

```csharp
public Auftrag? Finde(int auftragsnummer) =>
    auftraege.SingleOrDefault(
        auftrag => auftrag.Auftragsnummer == auftragsnummer);
```

In `AuftragRepositoryInDatenbank.cs` teilen sich beide Methoden die `Include`-Zeilen. Vergisst man sie bei einer, fehlen dort Kunde und Positionen:

```csharp
IQueryable<Auftrag> MitAllem =>
    kontext.Auftraege
        .Include(auftrag => auftrag.Kunde)
        .Include(auftrag => auftrag.Positionen)
            .ThenInclude(position => position.Artikel);

public Auftrag? Finde(int auftragsnummer) =>
    MitAllem.SingleOrDefault(
        auftrag => auftrag.Auftragsnummer == auftragsnummer);
```

Ein Test in `AuftragInDatenbankTests.cs`, der das vergessene `Include` bemerkt:

```csharp
[Fact]
public void Ein_gefundener_Auftrag_ist_vollstaendig()
{
    using (OrderFlowKontext kontext = datenbank.NeuerKontext())
    {
        NeueVerwaltung(kontext).NimmAn(BeginneAuftrag(kontext, menge: 1));
    }

    using OrderFlowKontext danach = datenbank.NeuerKontext();
    AuftragRepositoryInDatenbank auftraege = new(danach);

    Assert.Equal("Testkunde", auftraege.Finde(1001)?.Kunde.Name);
    Assert.Single(auftraege.Finde(1001)!.Positionen);
    Assert.Null(auftraege.Finde(4711));
}
```
