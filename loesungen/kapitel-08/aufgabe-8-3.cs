// Aufgabe 8.3: Verkauf unter Einkaufspreis verhindern
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

Handelsware lampe = new("LED-Lampe E27", einkaufspreis: 2.80m);

try
{
    lampe.SetzeVerkaufspreis(4.99m);
    Console.WriteLine($"{lampe.Verkaufspreis:C}");
    lampe.SetzeVerkaufspreis(2.50m);
}
catch (PreisZuNiedrigException fehler)
{
    Console.WriteLine(fehler.Message);
    Console.WriteLine($"Es fehlen {fehler.Fehlbetrag:C}.");
}

Console.WriteLine($"{lampe.Verkaufspreis:C}");

class Handelsware
{
    public string Bezeichnung { get; }
    public decimal Einkaufspreis { get; }
    public decimal Verkaufspreis { get; private set; }

    public Handelsware(string bezeichnung, decimal einkaufspreis)
    {
        Bezeichnung = bezeichnung;
        Einkaufspreis = einkaufspreis;
    }

    public void SetzeVerkaufspreis(decimal preis)
    {
        if (preis < Einkaufspreis)
        {
            throw new PreisZuNiedrigException(this, preis);
        }

        Verkaufspreis = preis;
    }
}

class PreisZuNiedrigException : Exception
{
    public decimal Fehlbetrag { get; }

    public PreisZuNiedrigException(Handelsware ware, decimal preis)
        : base($"{ware.Bezeichnung}: {preis:C} liegt unter Einkauf.") =>
        Fehlbetrag = ware.Einkaufspreis - preis;
}
