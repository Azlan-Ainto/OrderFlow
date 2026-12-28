// OrderFlow – Kapitel 5: Klassen & Objekte
using System.Globalization;
using System.Text;
using OrderFlow.Konsole;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

// null heißt: Es gibt noch keinen. Listen folgen in Kapitel 6.
Artikel? artikel = null;
Kunde? kunde = null;

bool programmLaeuft = true;

while (programmLaeuft)
{
    Anzeige.ZeigeMenue();
    string auswahl = Console.ReadLine() ?? "0";

    if (auswahl == "1")
    {
        artikel = new Artikel(
            Eingabe.LiesText("Artikelnummer: "),
            Eingabe.LiesText("Bezeichnung: "),
            Eingabe.LiesPreis("Nettopreis in Euro: "),
            Eingabe.LiesGanzzahl("Anfangsbestand: ", minimum: 0));
        Console.WriteLine($"{artikel.Bezeichnung} wurde erfasst.");
        continue;
    }

    if (auswahl == "6")
    {
        kunde = new Kunde(
            Eingabe.LiesText("Name: "),
            Eingabe.LiesText("Ort: "));
        Console.WriteLine($"Kundennummer: {kunde.Kundennummer}");
        continue;
    }

    if (auswahl == "0")
    {
        programmLaeuft = false;
        continue;
    }

    // Alle übrigen Punkte brauchen einen Artikel. Ab hier weiß auch
    // der Compiler, dass artikel nicht mehr null sein kann.
    if (artikel is null)
    {
        Console.WriteLine("Bitte zuerst einen Artikel erfassen.");
        continue;
    }

    switch (auswahl)
    {
        case "2":
            Anzeige.ZeigeArtikel(artikel);
            break;

        case "3":
            Anzeige.ZeigePreisstaffel(artikel);
            break;

        case "4":
            int bewegung = Eingabe.LiesGanzzahl(
                "Bewegung (+ Zugang, - Abgang): ");
            Console.WriteLine(artikel.VersucheBuchung(bewegung)
                ? $"Neuer Bestand: {artikel.Bestand} Stück"
                : $"Nur {artikel.Bestand} Stück auf Lager.");
            break;

        case "5":
            artikel.AenderePreis(
                Eingabe.LiesPreis("Neuer Nettopreis in Euro: "));
            Console.WriteLine($"Neuer Preis: {artikel.Nettopreis:C}");
            break;

        case "7":
            if (kunde is null)
            {
                Console.WriteLine("Bitte zuerst einen Kunden erfassen.");
                break;
            }

            int menge = Eingabe.LiesGanzzahl("Menge: ", minimum: 1);
            if (artikel.VersucheBuchung(-menge))
            {
                Anzeige.ZeigeAuftrag(new Auftrag(kunde, artikel, menge));
            }
            else
            {
                Console.WriteLine($"Nur {artikel.Bestand} auf Lager.");
            }
            break;

        default:
            Console.WriteLine($"\"{auswahl}\" steht nicht im Menü.");
            break;
    }
}

Console.WriteLine("Bis zum nächsten Mal!");
