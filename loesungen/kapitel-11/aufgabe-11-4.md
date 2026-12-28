# Aufgabe 11.4: Ein Kunde zieht um

In `Hauptmenue.cs` kommt ein Menüpunkt dazu, in `Anzeige.Menuepunkte` die passende Zeile `"Kunde umziehen"`:

```csharp
case "11": LasseKundeUmziehen(); break;
```

```csharp
void LasseKundeUmziehen()
{
    int nummer = Eingabe.LiesGanzzahl("Kundennummer: ");
    Kunde? kunde = kunden.Finde(nummer);
    if (kunde is null)
    {
        Console.WriteLine($"Kunde {nummer} ist nicht bekannt.");
        return;
    }

    kunde.ZieheUm(new Adresse(
        Eingabe.LiesText("Straße: "),
        Eingabe.LiesText("Postleitzahl: "),
        Eingabe.LiesText("Ort: ")));
    kunden.Aktualisiere(kunde);
    Console.WriteLine($"Neue Adresse: {kunde.Adresse}");
}
```

Ohne `kunden.Aktualisiere(kunde)` funktioniert mit `KundenRepositoryImSpeicher` scheinbar alles. Erst mit `--kunden-datei` fällt auf, dass die neue Adresse nach dem Neustart fehlt. Genau deshalb lohnt es sich, solche Fälle automatisch zu testen (Kapitel 12).
