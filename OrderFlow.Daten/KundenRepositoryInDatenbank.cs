using Microsoft.EntityFrameworkCore;
using OrderFlow.Core;

namespace OrderFlow.Daten;

public class KundenRepositoryInDatenbank(OrderFlowKontext kontext)
    : IKundenRepository
{
    const int ErsteNummer = 10001;

    public async Task<IReadOnlyCollection<Kunde>> LadeAlleAsync() =>
        await kontext.Kunden
            .OrderBy(kunde => kunde.Kundennummer)
            .ToListAsync();

    public Task<Kunde?> FindeAsync(int kundennummer) =>
        kontext.Kunden.SingleOrDefaultAsync(
            kunde => kunde.Kundennummer == kundennummer);

    public async Task<IReadOnlyCollection<Kunde>> SucheAsync(
        string suchbegriff)
    {
        string muster = $"%{Entschaerfe(suchbegriff)}%";
        return await kontext.Kunden
            .Where(kunde =>
                EF.Functions.Like(kunde.Name, muster, "\\") ||
                EF.Functions.Like(kunde.Adresse.Ort, muster, "\\"))
            .OrderBy(kunde => kunde.Name)
            .ToListAsync();
    }

    public async Task FuegeHinzuAsync(Kunde kunde)
    {
        // Das Fragezeichen macht aus einer leeren Tabelle ein null
        // statt einer Ausnahme.
        int? hoechste = await kontext.Kunden
            .MaxAsync(vorhanden => (int?)vorhanden.Kundennummer);
        kunde.WeiseNummerZu(hoechste + 1 ?? ErsteNummer);

        kontext.Kunden.Add(kunde);
        await kontext.SichereAsync();
    }

    // Der Kontext hat sich gemerkt, was sich am Kunden geändert hat.
    public Task AktualisiereAsync(Kunde kunde) => kontext.SichereAsync();

    // % und _ sind für LIKE Platzhalter. Mit einem \ davor sind sie
    // gewöhnliche Zeichen.
    static string Entschaerfe(string suchbegriff) =>
        suchbegriff
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
}
