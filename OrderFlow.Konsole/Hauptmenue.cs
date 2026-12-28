using Microsoft.Extensions.Logging;

namespace OrderFlow.Konsole;

// Verbindet Menü und Daten. Lager, Kunden und Aufträge bekommt das
// Hauptmenü von außen und muss nicht wissen, woher sie stammen.
class Hauptmenue
{
    readonly Lager lager;
    readonly Kundenkartei kunden;
    readonly List<Auftrag> auftraege;
    readonly ILogger protokoll;

    public Hauptmenue(
        Lager lager, Kundenkartei kunden,
        List<Auftrag> auftraege, ILogger protokoll)
    {
        this.lager = lager;
        this.kunden = kunden;
        this.auftraege = auftraege;
        this.protokoll = protokoll;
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

            try
            {
                FuehreAus(auswahl);
            }
            catch (GeschaeftsregelException fehler)
            {
                Console.WriteLine(fehler.Message);
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (Exception fehler)
            {
                protokoll.LogError(fehler,
                    "Unerwarteter Fehler, Menüpunkt {Auswahl}", auswahl);
                Console.WriteLine("Das hat leider nicht geklappt. " +
                    "Details stehen im Protokoll.");
            }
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
            case "10": ZeigeAuswertungen(); break;
            default:
                Console.WriteLine($"\"{auswahl}\" steht nicht im Menü.");
                break;
        }
    }

    void ErfasseArtikel()
    {
        string nummer = Eingabe.LiesText("Artikelnummer: ");
        string bezeichnung = Eingabe.LiesText("Bezeichnung: ");
        decimal preis = Eingabe.LiesPreis("Nettopreis in Euro: ");

        Artikel artikel;
        if (Eingabe.LiesJaNein("Liegt im Lager? (j/n) "))
        {
            int bestand =
                Eingabe.LiesGanzzahl("Anfangsbestand: ", minimum: 0);
            artikel = new Lagerartikel(
                nummer, bezeichnung, preis, bestand);
        }
        else
        {
            artikel = new Dienstleistung(nummer, bezeichnung, preis);
        }

        Console.WriteLine(lager.VersucheHinzufuegen(artikel)
            ? $"{artikel.Bezeichnung} wurde erfasst."
            : $"Die Nummer {artikel.Artikelnummer} gibt es schon.");
    }

    void ZeigePreisstaffel()
    {
        Artikel? artikel = WaehleArtikel();
        if (artikel is not null)
        {
            Anzeige.ZeigePreisstaffel(artikel, new Mengenrabatt());
        }
    }

    void BucheLagerbewegung()
    {
        Artikel? artikel = WaehleArtikel();
        if (artikel is null)
        {
            return;
        }

        // Nur Lagerartikel haben einen Bestand.
        if (artikel is not Lagerartikel lagerartikel)
        {
            Console.WriteLine($"{artikel} hat keinen Bestand.");
            return;
        }

        int bewegung = Eingabe.LiesGanzzahl("Bewegung (+/-): ");
        if (bewegung > 0)
        {
            lagerartikel.BucheZugang(bewegung);
        }
        else if (bewegung < 0)
        {
            lagerartikel.Entnehme(-bewegung);
        }

        Console.WriteLine($"Neuer Bestand: {lagerartikel.Bestand} Stück");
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
        string name = Eingabe.LiesText("Name: ");
        Adresse adresse = new(
            Eingabe.LiesText("Straße: "),
            Eingabe.LiesText("Postleitzahl: "),
            Eingabe.LiesText("Ort: "));

        Kunde kunde = new(name, adresse);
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

        Auftrag auftrag =
            new(kunde, DateOnly.FromDateTime(DateTime.Now));
        do
        {
            ErfassePosition(auftrag);
        } while (Eingabe.LiesJaNein("Weitere Position? (j/n) "));

        // Ein Auftrag ohne Positionen wäre nur eine leere Hülle.
        if (auftrag.Positionen.Count > 0)
        {
            auftraege.Add(auftrag);
            kunde.VermerkeAuftrag();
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
        try
        {
            auftrag.FuegeHinzu(artikel, menge);
        }
        catch (BestandNichtAusreichendException fehler)
        {
            // Hier abfangen, nicht erst im Hauptmenü: Sonst ginge der
            // ganze Auftrag verloren, obwohl nur eine Position fehlt.
            Console.WriteLine(fehler.Message);
            protokoll.LogWarning(
                "Fehlmenge {Artikelnummer}: {Bestand} statt {Angefordert}",
                fehler.Artikelnummer, fehler.Bestand, fehler.Angefordert);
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

    void ZeigeAuswertungen()
    {
        Anzeige.ZeigeMonatsumsaetze(
            Auswertung.ErmittleMonatsumsaetze(auftraege));
        Anzeige.ZeigeTopKunden(
            Auswertung.ErmittleTopKunden(auftraege, anzahl: 3));
        Anzeige.ZeigeArtikelabsatz(
            Auswertung.ErmittleArtikelabsatz(auftraege));
        Anzeige.ZeigeKritischeBestaende(
            Auswertung.ErmittleKritischeBestaende(lager.AlleArtikel));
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
