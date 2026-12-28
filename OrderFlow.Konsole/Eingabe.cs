using System.Globalization;

namespace OrderFlow.Konsole;

// Jede Methode fragt so lange nach, bis die Eingabe gültig ist.
static class Eingabe
{
    // Tausenderpunkte sind bewusst nicht erlaubt: Sonst würde aus der
    // Eingabe "12.50" unbemerkt ein Preis von 1.250 Euro.
    public const NumberStyles Preisformat =
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    public static string LiesText(string frage)
    {
        while (true)
        {
            Console.Write(frage);
            string text = LiesZeile().Trim();
            if (text != "")
            {
                return text;
            }

            Console.WriteLine("Bitte etwas eingeben.");
        }
    }

    public static decimal LiesPreis(string frage)
    {
        while (true)
        {
            Console.Write(frage);
            bool istZahl = decimal.TryParse(
                LiesZeile(),
                Preisformat,
                CultureInfo.CurrentCulture,
                out decimal preis);

            if (istZahl && preis > 0)
            {
                return preis;
            }

            Console.WriteLine("Bitte einen Preis wie 12,50 eingeben.");
        }
    }

    public static int LiesGanzzahl(
        string frage, int minimum = int.MinValue)
    {
        while (true)
        {
            Console.Write(frage);
            if (!int.TryParse(LiesZeile(), out int zahl))
            {
                Console.WriteLine("Bitte eine ganze Zahl eingeben.");
            }
            else if (zahl < minimum)
            {
                Console.WriteLine($"Der kleinste Wert ist {minimum}.");
            }
            else
            {
                return zahl;
            }
        }
    }

    public static bool LiesJaNein(string frage)
    {
        while (true)
        {
            string antwort = LiesText(frage).ToLower();
            if (antwort is "j" or "n")
            {
                return antwort == "j";
            }

            Console.WriteLine("Bitte j oder n eingeben.");
        }
    }

    // Bricht die Eingabe ab, liefert ReadLine null. Ohne diese Ausnahme
    // würden die Schleifen oben dann endlos weiterfragen.
    static string LiesZeile() =>
        Console.ReadLine() ?? throw new EndOfStreamException();
}
