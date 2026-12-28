// Aufgabe 5.1: Gutschein
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("de-DE");

Gutschein gutschein = new Gutschein("SOMMER-50", 50m);

Console.WriteLine(gutschein.VersucheEinloesen(30m));
Console.WriteLine(gutschein.VersucheEinloesen(30m));
Console.WriteLine($"Restwert: {gutschein.Restwert:C}");

class Gutschein
{
    public string Code { get; }
    public decimal Restwert { get; private set; }

    public Gutschein(string code, decimal wert)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(wert);
        Code = code;
        Restwert = wert;
    }

    public bool VersucheEinloesen(decimal betrag)
    {
        // Ohne die Prüfung auf 0 könnte ein negativer Betrag den
        // Gutschein wieder aufladen.
        if (betrag <= 0 || betrag > Restwert)
        {
            return false;
        }

        Restwert -= betrag;
        return true;
    }
}
