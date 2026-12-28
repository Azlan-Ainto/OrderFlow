using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OrderFlow.Core;

namespace OrderFlow.Konsole;

// Zeigt das Menü und sorgt dafür, dass jeder Menüpunkt ein eigener
// Arbeitsgang ist: Was dabei schiefgeht, bleibt ohne Folgen für den
// nächsten.
class Hauptmenue(
    IServiceScopeFactory arbeitsgaenge,
    ILogger<Hauptmenue> protokoll)
{
    public async Task StarteAsync()
    {
        while (true)
        {
            Anzeige.ZeigeMenue();
            string auswahl = Console.ReadLine() ?? "0";
            if (auswahl == "0")
            {
                return;
            }

            try
            {
                await using AsyncServiceScope arbeitsgang =
                    arbeitsgaenge.CreateAsyncScope();
                await arbeitsgang.ServiceProvider
                    .GetRequiredService<Menuebefehle>()
                    .FuehreAusAsync(auswahl);
            }
            catch (GeschaeftsregelException fehler)
            {
                Console.WriteLine(fehler.Message);
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (Exception fehler)
            {
                protokoll.LogError(fehler,
                    "Unerwarteter Fehler, Menüpunkt {Auswahl}", auswahl);
                Console.WriteLine("Das hat leider nicht geklappt. " +
                    "Details stehen im Protokoll.");
            }
        }
    }
}
