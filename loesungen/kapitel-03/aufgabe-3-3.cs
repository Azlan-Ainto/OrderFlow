// Aufgabe 3.3: Kassenbon mit beliebig vielen Beträgen
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

decimal summe = 0m;
int anzahl = 0;

while (true)
{
    Console.Write("Betrag (0 = fertig): ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal betrag))
    {
        Console.WriteLine("Das war kein Betrag.");
        continue;
    }

    if (betrag == 0)
    {
        break;
    }

    summe += betrag;
    anzahl++;
}

Console.WriteLine($"Summe:        {summe:C}");

// Ohne diese Prüfung würde bei null Beträgen durch 0 geteilt.
if (anzahl > 0)
{
    Console.WriteLine($"Durchschnitt: {summe / anzahl:C}");
}
