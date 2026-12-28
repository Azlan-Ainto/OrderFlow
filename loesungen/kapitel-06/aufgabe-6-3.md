# Aufgabe 6.3: Artikel entfernen

Neue Methode in `Lager.cs`:

    // Solange noch Ware da ist, darf der Artikel nicht verschwinden.
    // Sonst läge im Regal etwas, das OrderFlow nicht mehr kennt.
    public bool VersucheEntfernen(string artikelnummer)
    {
        Artikel? artikel = Finde(artikelnummer);
        return artikel is { Bestand: 0 }
            && artikelNachNummer.Remove(artikelnummer);
    }

`artikel is { Bestand: 0 }` prüft zwei Dinge auf einmal: Der Artikel ist nicht `null`, und sein Bestand ist 0. Ausgeschrieben lautet die Bedingung `artikel is not null && artikel.Bestand == 0`.

Danach fehlen noch der Menüpunkt in `Anzeige.cs`, der Fall im `switch` und eine Methode `EntferneArtikel` in `Hauptmenue.cs`.
