// OrderFlow – Kapitel 4: Methoden & Debugging
using System.Globalization;
using System.Text;
using OrderFlow.Konsole;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

// Noch kennt OrderFlow genau einen Artikel. Listen folgen in Kapitel 6.
bool artikelErfasst = false;
string bezeichnung = "";
decimal nettopreis = 0m;
int bestand = 0;

bool programmLaeuft = true;

while (programmLaeuft)
{
    Anzeige.ZeigeMenue();
    string auswahl = Console.ReadLine() ?? "0";

    // Die Punkte 2 bis 4 brauchen einen Artikel. Ohne diese Prüfung
    // würde OrderFlow mit dem Preis 0 rechnen.
    bool brauchtArtikel = auswahl is "2" or "3" or "4";
    if (brauchtArtikel && !artikelErfasst)
    {
        Console.WriteLine("Bitte zuerst einen Artikel erfassen.");
        continue;
    }

    switch (auswahl)
    {
        case "1":
            bezeichnung = Eingabe.LiesText("Bezeichnung: ");
            nettopreis = Eingabe.LiesPreis("Nettopreis in Euro: ");
            bestand = Eingabe.LiesGanzzahl("Anfangsbestand: ", minimum: 0);
            artikelErfasst = true;
            Console.WriteLine($"{bezeichnung} wurde erfasst.");
            break;

        case "2":
            Anzeige.ZeigeArtikel(bezeichnung, nettopreis, bestand);
            break;

        case "3":
            Anzeige.ZeigePreisstaffel(nettopreis);
            break;

        case "4":
            int bewegung = Eingabe.LiesGanzzahl(
                "Bewegung (+ Zugang, - Abgang): ");

            if (Lager.VersucheBuchung(
                    bestand, bewegung, out int neuerBestand))
            {
                bestand = neuerBestand;
                Console.WriteLine($"Neuer Bestand: {bestand} Stück");
            }
            else
            {
                Console.WriteLine($"Nur {bestand} Stück auf Lager.");
            }
            break;

        case "0":
            programmLaeuft = false;
            break;

        default:
            Console.WriteLine($"\"{auswahl}\" steht nicht im Menü.");
            break;
    }
}

Console.WriteLine("Bis zum nächsten Mal!");
