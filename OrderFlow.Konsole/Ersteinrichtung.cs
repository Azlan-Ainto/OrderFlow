using Microsoft.Extensions.Logging;
using OrderFlow.Core;

namespace OrderFlow.Konsole;

// Füllt eine leere Datenbank mit der Preisliste und den Beispielen. Ab
// dem zweiten Start gilt, was in der Datenbank steht.
class Ersteinrichtung(
    IArtikelRepository sortiment,
    Artikelimport import,
    Beispieldaten beispiele,
    ILogger<Ersteinrichtung> protokoll)
{
    public async Task FuehreAusAsync(string preisliste)
    {
        if ((await sortiment.LadeAlleAsync()).Count > 0)
        {
            return;
        }

        try
        {
            foreach (Artikel artikel in await import.LadeAsync(preisliste))
            {
                await sortiment.VersucheHinzufuegenAsync(artikel);
            }
        }
        catch (IOException fehler)
        {
            // Ohne Artikelliste kann man weiterarbeiten, nur mühsamer.
            protokoll.LogError(
                fehler, "{Pfad} ist nicht lesbar", preisliste);
            Console.WriteLine(
                "Artikelliste nicht lesbar, Lager ist leer.");
        }

        await beispiele.FuelleWennLeerAsync();
    }
}
