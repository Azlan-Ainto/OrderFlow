// OrderFlow – Kapitel 3: Ablaufsteuerung
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

const decimal Mehrwertsteuersatz = 0.19m;
const int Mindestbestand = 10;

// Tausenderpunkte sind bewusst nicht erlaubt: Sonst würde aus der
// Eingabe "12.50" unbemerkt ein Preis von 1.250 Euro.
const NumberStyles Preisformat =
    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

string[] menuepunkte =
[
    "Artikel erfassen",
    "Artikel anzeigen",
    "Preisstaffel anzeigen",
    "Lagerbewegung buchen"
];

int[] staffelmengen = [1, 10, 50, 100];

// Noch kennt OrderFlow genau einen Artikel. Listen folgen in Kapitel 6.
bool artikelErfasst = false;
string bezeichnung = "";
decimal nettopreis = 0m;
int bestand = 0;

bool programmLaeuft = true;

while (programmLaeuft)
{
    Console.WriteLine();
    Console.WriteLine("=== OrderFlow ===");
    for (int i = 0; i < menuepunkte.Length; i++)
    {
        Console.WriteLine($"[{i + 1}] {menuepunkte[i]}");
    }
    Console.WriteLine("[0] Beenden");
    Console.Write("Auswahl: ");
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
            do
            {
                Console.Write("Bezeichnung: ");
                bezeichnung = (Console.ReadLine() ?? "").Trim();
            } while (bezeichnung == "");

            Console.Write("Nettopreis in Euro: ");
            while (!decimal.TryParse(Console.ReadLine(), Preisformat,
                       CultureInfo.CurrentCulture, out nettopreis)
                   || nettopreis <= 0)
            {
                Console.Write("Bitte einen Preis wie 12,50 eingeben: ");
            }

            Console.Write("Anfangsbestand: ");
            while (!int.TryParse(Console.ReadLine(), out bestand)
                   || bestand < 0)
            {
                Console.Write("Bitte eine ganze Zahl ab 0 eingeben: ");
            }

            artikelErfasst = true;
            Console.WriteLine($"{bezeichnung} wurde erfasst.");
            break;

        case "2":
            Console.WriteLine($"Artikel:     {bezeichnung}");
            Console.WriteLine($"Nettopreis:  {nettopreis:C}");
            Console.WriteLine($"Bestand:     {bestand} Stück");

            if (bestand == 0)
            {
                Console.WriteLine("Status:      ausverkauft");
            }
            else if (bestand < Mindestbestand)
            {
                Console.WriteLine("Status:      bald nachbestellen");
            }
            else
            {
                Console.WriteLine("Status:      ausreichend");
            }
            break;

        case "3":
            Console.WriteLine(" Menge  Rabatt   Bruttosumme");
            foreach (int menge in staffelmengen)
            {
                decimal rabattsatz = menge switch
                {
                    >= 100 => 0.10m,
                    >= 50 => 0.05m,
                    >= 10 => 0.02m,
                    _ => 0m
                };

                decimal nettosumme = Math.Round(
                    nettopreis * menge * (1 - rabattsatz),
                    2,
                    MidpointRounding.AwayFromZero);

                decimal steuerbetrag = Math.Round(
                    nettosumme * Mehrwertsteuersatz,
                    2,
                    MidpointRounding.AwayFromZero);

                decimal bruttosumme = nettosumme + steuerbetrag;

                Console.WriteLine(
                    $"{menge,6}{rabattsatz,8:P0}{bruttosumme,14:C}");
            }
            break;

        case "4":
            Console.Write("Bewegung (+ Zugang, - Abgang): ");
            if (!int.TryParse(Console.ReadLine(), out int bewegung))
            {
                Console.WriteLine("Das war keine ganze Zahl.");
            }
            else if (bestand + bewegung < 0)
            {
                Console.WriteLine($"Nur {bestand} Stück auf Lager.");
            }
            else
            {
                bestand += bewegung;
                Console.WriteLine($"Neuer Bestand: {bestand} Stück");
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
