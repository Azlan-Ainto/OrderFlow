using Microsoft.Extensions.Logging;

namespace OrderFlow.Core;

public class Artikelimport(ILogger<Artikelimport> protokoll)
{
    public async Task<List<Artikel>> LadeAsync(string pfad)
    {
        using StreamReader datei = new(pfad);
        return await LadeAsync(datei, Path.GetFileName(pfad));
    }

    // Liest aus jeder Quelle, die Zeilen liefert. Der Name dient nur
    // dem Protokoll.
    public async Task<List<Artikel>> LadeAsync(
        TextReader quelle, string dateiname)
    {
        List<Artikel> artikel = [];
        int zeilennummer = 1;
        await quelle.ReadLineAsync(); // Überschriften

        while (await quelle.ReadLineAsync() is string zeile)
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
        decimal preis = Geldbetrag.Lies(felder[3]);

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
