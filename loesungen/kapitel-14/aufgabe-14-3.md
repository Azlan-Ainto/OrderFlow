# Aufgabe 14.3: E-Mail-Adresse

In `Kunde.cs` kommt eine Eigenschaft dazu, die leer sein darf:

```csharp
public string? Email { get; private set; }

public void HinterlegeEmail(string? email) => Email = email;
```

In `KundeKonfiguration.cs` ist nichts nötig, denn Eigenschaften mit `get` und `set` findet EF Core von selbst. Danach die Migration:

    dotnet ef migrations add KundenEmail --project OrderFlow.Daten

Sie fügt eine Spalte mit `nullable: true` an. Für vorhandene Kunden steht dort `NULL`, und das ist genau richtig: Wir kennen ihre Adresse noch nicht. Anders als beim Mindestbestand muss hier nichts von Hand ergänzt werden.

Wäre die Eigenschaft ein `string` ohne Fragezeichen, bräuchte die Migration einen Vorgabewert. EF Core schlägt dann einen leeren Text vor. Das wäre eine Behauptung, die nicht stimmt: Ein leerer Text sieht aus wie eine bekannte, aber leere Adresse.
