// Aufgabe 4.1: Skonto mit optionalem Parameter
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

Console.WriteLine($"{BerechneZahlbetrag(200m):C}");
Console.WriteLine($"{BerechneZahlbetrag(200m, skontosatz: 0.03m):C}");

static decimal BerechneZahlbetrag(
    decimal rechnungsbetrag, decimal skontosatz = 0.02m)
{
    decimal skonto = Math.Round(
        rechnungsbetrag * skontosatz, 2, MidpointRounding.AwayFromZero);
    return rechnungsbetrag - skonto;
}
