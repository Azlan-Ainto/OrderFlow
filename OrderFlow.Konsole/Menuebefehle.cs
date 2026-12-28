using Microsoft.Extensions.Logging;
using OrderFlow.Core;

namespace OrderFlow.Konsole;

// Führt einen einzelnen Menüpunkt aus. Für jeden entsteht ein neues
// Objekt mit einem frischen Zugang zur Datenbank.
class Menuebefehle(
    IArtikelRepository sortiment,
    IKundenRepository kunden,
    Auftragsverwaltung verwaltung,
    ILogger<Menuebefehle> protokoll)
{
    public async Task FuehreAusAsync(string auswahl)
    {
        switch (auswahl)
        {
            case "1": await ErfasseArtikelAsync(); break;
            case "2": await ZeigeArtikellisteAsync(); break;
            case "3": await ZeigePreisstaffelAsync(); break;
            case "4": await BucheLagerbewegungAsync(); break;
            case "5": await AenderePreisAsync(); break;
            case "6": await ErfasseKundeAsync(); break;
            case "7": await ZeigeKundenlisteAsync(); break;
            case "8": await LegeAuftragAnAsync(); break;
            case "9": await ZeigeAuftraegeAsync(); break;
            case "10": await ZeigeAuswertungenAsync(); break;
            case "11": await LegeMindestbestandFestAsync(); break;
            case "12": await StorniereAuftragAsync(); break;
            case "13": await SucheKundeAsync(); break;
            default:
                Console.WriteLine($"\"{auswahl}\" steht nicht im Menü.");
                break;
        }
    }

    async Task ErfasseArtikelAsync()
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

        Console.WriteLine(await sortiment.VersucheHinzufuegenAsync(artikel)
            ? $"{artikel.Bezeichnung} wurde erfasst."
            : $"Die Nummer {artikel.Artikelnummer} gibt es schon.");
    }

    async Task ZeigeArtikellisteAsync() =>
        Anzeige.ZeigeArtikelliste(await sortiment.LadeAlleAsync());

    async Task ZeigeKundenlisteAsync() =>
        Anzeige.ZeigeKundenliste(await kunden.LadeAlleAsync());

    async Task ZeigePreisstaffelAsync()
    {
        Artikel? artikel = await WaehleArtikelAsync();
        if (artikel is not null)
        {
            Anzeige.ZeigePreisstaffel(artikel, new Mengenrabatt());
        }
    }

    async Task BucheLagerbewegungAsync()
    {
        Artikel? artikel = await WaehleArtikelAsync();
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

        await sortiment.AktualisiereAsync(lagerartikel);
        Console.WriteLine($"Neuer Bestand: {lagerartikel.Bestand} Stück");
    }

    async Task AenderePreisAsync()
    {
        Artikel? artikel = await WaehleArtikelAsync();
        if (artikel is null)
        {
            return;
        }

        artikel.AenderePreis(Eingabe.LiesPreis("Neuer Nettopreis: "));
        await sortiment.AktualisiereAsync(artikel);
        Console.WriteLine($"Neuer Preis: {artikel.Nettopreis:C}");
    }

    async Task ErfasseKundeAsync()
    {
        string name = Eingabe.LiesText("Name: ");
        Adresse adresse = new(
            Eingabe.LiesText("Straße: "),
            Eingabe.LiesText("Postleitzahl: "),
            Eingabe.LiesText("Ort: "));

        Kunde kunde = new(name, adresse);
        await kunden.FuegeHinzuAsync(kunde);
        Console.WriteLine($"Kundennummer: {kunde.Kundennummer}");
    }

    async Task LegeAuftragAnAsync()
    {
        int nummer = Eingabe.LiesGanzzahl("Kundennummer: ");
        Kunde? kunde = await kunden.FindeAsync(nummer);
        if (kunde is null)
        {
            Console.WriteLine($"Kunde {nummer} ist nicht bekannt.");
            return;
        }

        Auftrag auftrag = verwaltung.Beginne(kunde);
        do
        {
            await ErfassePositionAsync(auftrag);
        } while (Eingabe.LiesJaNein("Weitere Position? (j/n) "));

        await verwaltung.NimmAnAsync(auftrag);
        Anzeige.ZeigeAuftrag(auftrag);
    }

    async Task ErfassePositionAsync(Auftrag auftrag)
    {
        Artikel? artikel = await WaehleArtikelAsync();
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

    async Task ZeigeAuftraegeAsync()
    {
        IReadOnlyCollection<Auftrag> auftraege =
            await verwaltung.LadeAlleAsync();
        foreach (Auftrag auftrag in auftraege)
        {
            Anzeige.ZeigeAuftrag(auftrag);
            Console.WriteLine();
        }
        Console.WriteLine($"Anzahl Aufträge: {auftraege.Count}");
    }

    async Task ZeigeAuswertungenAsync()
    {
        IReadOnlyCollection<Auftrag> auftraege =
            await verwaltung.LadeAlleAsync();

        Anzeige.ZeigeMonatsumsaetze(
            Auswertung.ErmittleMonatsumsaetze(auftraege));
        Anzeige.ZeigeTopKunden(
            Auswertung.ErmittleTopKunden(auftraege, anzahl: 3));
        Anzeige.ZeigeArtikelabsatz(
            Auswertung.ErmittleArtikelabsatz(auftraege));
        Anzeige.ZeigeKritischeBestaende(
            Auswertung.ErmittleKritischeBestaende(
                await sortiment.LadeAlleAsync()));
    }

    async Task LegeMindestbestandFestAsync()
    {
        if (await WaehleArtikelAsync() is not Lagerartikel artikel)
        {
            Console.WriteLine("Einen Mindestbestand hat nur Lagerware.");
            return;
        }

        artikel.LegeMindestbestandFest(
            Eingabe.LiesGanzzahl("Mindestbestand: ", minimum: 0));
        await sortiment.AktualisiereAsync(artikel);
        Console.WriteLine($"{artikel}: {artikel.Verfuegbarkeit}");
    }

    async Task StorniereAuftragAsync()
    {
        int nummer = Eingabe.LiesGanzzahl("Auftragsnummer: ");
        if (!Eingabe.LiesJaNein($"Auftrag {nummer} stornieren? (j/n) "))
        {
            return;
        }

        Anzeige.ZeigeAuftrag(await verwaltung.StorniereAsync(nummer));
    }

    async Task SucheKundeAsync()
    {
        string suchbegriff = Eingabe.LiesText("Name oder Ort: ");
        IReadOnlyCollection<Kunde> treffer =
            await kunden.SucheAsync(suchbegriff);
        Anzeige.ZeigeKundenliste(treffer);
        Console.WriteLine($"{treffer.Count} Treffer");
    }

    async Task<Artikel?> WaehleArtikelAsync()
    {
        string nummer = Eingabe.LiesText("Artikelnummer: ");
        Artikel? artikel = await sortiment.FindeAsync(nummer);
        if (artikel is null)
        {
            Console.WriteLine($"Artikel {nummer} ist nicht bekannt.");
        }

        return artikel;
    }
}
