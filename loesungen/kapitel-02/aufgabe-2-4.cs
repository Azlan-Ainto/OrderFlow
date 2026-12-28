// Aufgabe 2.4: Etikett mit fester Breite
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

string artikelnummer = "A-1042";
string bezeichnung = "LED-Lampe E27";
decimal bruttopreis = 5.94m;
DateOnly druckdatum = new DateOnly(2027, 1, 15);

Console.WriteLine("+--------------------------+");
Console.WriteLine($"| {bezeichnung,-24} |");
Console.WriteLine($"| {artikelnummer,-12}{bruttopreis,12:C} |");
Console.WriteLine($"| {druckdatum,24:dd.MM.yyyy} |");
Console.WriteLine("+--------------------------+");
