// Aufgabe 2.3: Mehrwertsteuer aus dem Bruttopreis herausrechnen
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

const decimal Mehrwertsteuersatz = 0.19m;

Console.Write("Bruttopreis: ");
decimal bruttopreis = decimal.Parse(Console.ReadLine() ?? "");

// 119 % sind der Bruttopreis, gesucht sind 100 %. Deshalb teilen wir
// durch 1,19. 19 % vom Brutto abzuziehen wäre falsch.
decimal nettopreis = Math.Round(
    bruttopreis / (1 + Mehrwertsteuersatz),
    2,
    MidpointRounding.AwayFromZero);

Console.WriteLine($"Nettopreis:      {nettopreis,10:C}");
Console.WriteLine($"Enthaltene MwSt.:{bruttopreis - nettopreis,10:C}");
