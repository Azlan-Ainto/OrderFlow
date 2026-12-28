namespace OrderFlow.Konsole;

// Verbindet Menü und Daten. Lager, Kunden und Aufträge bekommt das
// Hauptmenü von außen und muss nicht wissen, woher sie stammen.
class Hauptmenue
{
    readonly Lager lager;
    readonly Kundenkartei kunden;
    readonly List<Auftrag> auftraege;

    public Hauptmenue(
        Lager lager, Kundenkartei kunden, List<Auftrag> auftraege)
    {
        this.lager = lager;
        this.kunden = kunden;
        this.auftraege = auftraege;
    }

    public void Starte()
    {
        while (true)
        {
            Anzeige.ZeigeMenue();
            string auswahl = Console.ReadLine() ?? "0";
            if (auswahl == "0")
            {
                return;
            }

            FuehreAus(auswahl);
        }
    }

    void FuehreAus(string auswahl)
    {
        switch (auswahl)
        {
            case "1": ErfasseArtikel(); break;
            case "2": Anzeige.ZeigeArtikelliste(lager.AlleArtikel); break;
            case "3": ZeigePreisstaffel(); break;
            case "4": BucheLagerbewegung(); break;
            case "5": AenderePreis(); break;
            case "6": ErfasseKunde(); break;
            case "7": Anzeige.ZeigeKundenliste(kunden.AlleKunden); break;
            case "8": LegeAuftragAn(); break;
            case "9": ZeigeAuftraege(); break;
            default:
                Console.WriteLine($"\"{auswahl}\" steht nicht im Menü.");
                break;
        }
    }

    void ErfasseArtikel()
    {
        Artikel artikel = new(
            Eingabe.LiesText("Artikelnummer: "),
            Eingabe.LiesText("Bezeichnung: "),
            Eingabe.LiesPreis("Nettopreis in Euro: "),
            Eingabe.LiesGanzzahl("Anfangsbestand: ", minimum: 0));

        Console.WriteLine(lager.VersucheHinzufuegen(artikel)
            ? $"{artikel.Bezeichnung} wurde erfasst."
            : $"Die Nummer {artikel.Artikelnummer} gibt es schon.");
    }

    void ZeigePreisstaffel()
    {
        Artikel? artikel = WaehleArtikel();
        if (artikel is not null)
        {
            Anzeige.ZeigePreisstaffel(artikel);
        }
    }

    void BucheLagerbewegung()
    {
        Artikel? artikel = WaehleArtikel();
        if (artikel is null)
        {
            return;
        }

        int bewegung = Eingabe.LiesGanzzahl("Bewegung (+/-): ");
        Console.WriteLine(artikel.VersucheBuchung(bewegung)
            ? $"Neuer Bestand: {artikel.Bestand} Stück"
            : $"Nur {artikel.Bestand} Stück auf Lager.");
    }

    void AenderePreis()
    {
        Artikel? artikel = WaehleArtikel();
        if (artikel is null)
        {
            return;
        }

        artikel.AenderePreis(Eingabe.LiesPreis("Neuer Nettopreis: "));
        Console.WriteLine($"Neuer Preis: {artikel.Nettopreis:C}");
    }

    void ErfasseKunde()
    {
        Kunde kunde = new(
            Eingabe.LiesText("Name: "), Eingabe.LiesText("Ort: "));
        kunden.FuegeHinzu(kunde);
        Console.WriteLine($"Kundennummer: {kunde.Kundennummer}");
    }

    void LegeAuftragAn()
    {
        int nummer = Eingabe.LiesGanzzahl("Kundennummer: ");
        Kunde? kunde = kunden.Finde(nummer);
        if (kunde is null)
        {
            Console.WriteLine($"Kunde {nummer} ist nicht bekannt.");
            return;
        }

        Auftrag auftrag = new(kunde);
        do
        {
            ErfassePosition(auftrag);
        } while (Eingabe.LiesJaNein("Weitere Position? (j/n) "));

        // Ein Auftrag ohne Positionen wäre nur eine leere Hülle.
        if (auftrag.Positionen.Count > 0)
        {
            auftraege.Add(auftrag);
            Anzeige.ZeigeAuftrag(auftrag);
        }
    }

    void ErfassePosition(Auftrag auftrag)
    {
        Artikel? artikel = WaehleArtikel();
        if (artikel is null)
        {
            return;
        }

        int menge = Eingabe.LiesGanzzahl("Menge: ", minimum: 1);
        if (!auftrag.VersucheHinzufuegen(artikel, menge))
        {
            Console.WriteLine($"Nur {artikel.Bestand} Stück auf Lager.");
        }
    }

    void ZeigeAuftraege()
    {
        foreach (Auftrag auftrag in auftraege)
        {
            Anzeige.ZeigeAuftrag(auftrag);
            Console.WriteLine();
        }
        Console.WriteLine($"Anzahl Aufträge: {auftraege.Count}");
    }

    Artikel? WaehleArtikel()
    {
        string nummer = Eingabe.LiesText("Artikelnummer: ");
        Artikel? artikel = lager.Finde(nummer);
        if (artikel is null)
        {
            Console.WriteLine($"Artikel {nummer} ist nicht bekannt.");
        }

        return artikel;
    }
}
