// Aufgabe 3.1: Versandkosten
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

const decimal FreiAb = 50m;
const decimal Standardversand = 5.90m;
const decimal Expresszuschlag = 7.50m;

Console.Write("Bestellwert: ");
if (!decimal.TryParse(Console.ReadLine(), out decimal bestellwert)
    || bestellwert <= 0)
{
    Console.WriteLine("Kein gültiger Bestellwert.");
    return;
}

Console.Write("Express (j/n): ");
bool istExpress = Console.ReadLine() == "j";

decimal versandkosten = bestellwert >= FreiAb ? 0m : Standardversand;

// Der Zuschlag gilt auch bei freiem Standardversand.
if (istExpress)
{
    versandkosten += Expresszuschlag;
}

Console.WriteLine($"Versandkosten: {versandkosten:C}");
