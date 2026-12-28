using System.Globalization;

namespace OrderFlow.Core;

// Die eine Stelle, an der festgelegt ist, wie ein Betrag geschrieben
// wird. Tastatur und Preisliste halten sich beide daran.
public static class Geldbetrag
{
    // Tausenderpunkte sind bewusst nicht erlaubt: Sonst würde aus der
    // Eingabe "12.50" unbemerkt ein Preis von 1.250 Euro.
    const NumberStyles Format =
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    public static decimal Lies(string text) =>
        decimal.Parse(text, Format, CultureInfo.CurrentCulture);

    public static bool VersucheZuLesen(string text, out decimal betrag) =>
        decimal.TryParse(
            text, Format, CultureInfo.CurrentCulture, out betrag);
}
