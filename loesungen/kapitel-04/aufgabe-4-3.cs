// Aufgabe 4.3: Kassenbon in Methoden aufgeteilt
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

decimal summe = 0m;
int anzahl = 0;

decimal betrag = LiesBetrag();
while (betrag != 0)
{
    summe += betrag;
    anzahl++;
    betrag = LiesBetrag();
}

Console.WriteLine($"Summe:        {summe:C}");
Console.WriteLine($"Durchschnitt: {BerechneDurchschnitt(summe, anzahl):C}");

static decimal LiesBetrag()
{
    while (true)
    {
        Console.Write("Betrag (0 = fertig): ");
        if (decimal.TryParse(Console.ReadLine(), out decimal eingabe))
        {
            return eingabe;
        }

        Console.WriteLine("Das war kein Betrag.");
    }
}

static decimal BerechneDurchschnitt(decimal summe, int anzahl) =>
    anzahl == 0 ? 0m : summe / anzahl;
