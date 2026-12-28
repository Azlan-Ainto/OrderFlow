using System.Globalization;
using Microsoft.Extensions.Logging;

namespace OrderFlow.Konsole;

class Artikelimport
{
    readonly ILogger protokoll;

    public Artikelimport(ILogger protokoll) => this.protokoll = protokoll;

    public List<Artikel> Lade(string pfad)
    {
        List<Artikel> artikel = [];
        string dateiname = Path.GetFileName(pfad);
        int zeilennummer = 1;

        using StreamReader datei = new(pfad);
        datei.ReadLine(); // Überschriften

        while (datei.ReadLine() is string zeile)
        {
            zeilennummer++;
            try
            {
                artikel.Add(WandleUm(zeile));
            }
            catch (Exception fehler)
                when (fehler is FormatException or ArgumentException)
            {
                // Eine schlechte Zeile soll die guten nicht aufhalten.
                protokoll.LogWarning(
                    "{Datei}, Zeile {Zeilennummer} übersprungen: {Grund}",
                    dateiname, zeilennummer, fehler.Message);
            }
        }

        protokoll.LogInformation(
            "{Anzahl} Artikel aus {Datei} geladen",
            artikel.Count, dateiname);
        return artikel;
    }

    static Artikel WandleUm(string zeile)
    {
        string[] felder = zeile.Split(';');
        if (felder.Length != 5)
        {
            throw new FormatException(
                $"5 Felder erwartet, {felder.Length} gefunden.");
        }

        string nummer = felder[0];
        string bezeichnung = felder[2];
        decimal preis = decimal.Parse(
            felder[3], Eingabe.Preisformat, CultureInfo.CurrentCulture);

        return felder[1] switch
        {
            "Lager" => new Lagerartikel(
                nummer, bezeichnung, preis, int.Parse(felder[4])),
            "Dienst" => new Dienstleistung(nummer, bezeichnung, preis),
            _ => throw new FormatException(
                $"Unbekannte Art \"{felder[1]}\".")
        };
    }
}
