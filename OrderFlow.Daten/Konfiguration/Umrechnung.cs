using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace OrderFlow.Daten.Konfiguration;

// SQLite kennt keinen exakten Dezimaltyp. Deshalb stehen Beträge in
// ganzen Cent und Rabatte in Prozent in der Datenbank.
static class Umrechnung
{
    public static readonly ValueConverter<decimal, long> InCent = new(
        betrag => (long)(betrag * 100m),
        cent => cent / 100m);

    public static readonly ValueConverter<decimal, double> InProzent = new(
        satz => (double)(satz * 100m),
        prozent => (decimal)prozent / 100m);
}
