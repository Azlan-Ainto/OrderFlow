// Aufgabe 7.4: Versandarten
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

IVersandart[] versandarten =
    [new Abholung(), new Standardversand(), new Expressversand()];

foreach (IVersandart versandart in versandarten)
{
    Console.WriteLine(
        $"{versandart.Name,-10}{versandart.BerechneKosten(62m),8:C}");
}

interface IVersandart
{
    string Name { get; }
    decimal BerechneKosten(decimal bestellwert);
}

class Abholung : IVersandart
{
    public string Name => "Abholung";
    public decimal BerechneKosten(decimal bestellwert) => 0m;
}

class Standardversand : IVersandart
{
    public string Name => "Standard";
    public decimal BerechneKosten(decimal bestellwert) =>
        bestellwert >= 50m ? 0m : 5.90m;
}

class Expressversand : IVersandart
{
    readonly Standardversand standard = new();

    public string Name => "Express";
    public decimal BerechneKosten(decimal bestellwert) =>
        standard.BerechneKosten(bestellwert) + 7.50m;
}
