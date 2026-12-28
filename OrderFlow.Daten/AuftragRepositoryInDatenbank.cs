using Microsoft.EntityFrameworkCore;
using OrderFlow.Core;

namespace OrderFlow.Daten;

public class AuftragRepositoryInDatenbank(OrderFlowKontext kontext)
    : IAuftragRepository
{
    const int ErsteNummer = 1001;

    public async Task<IReadOnlyCollection<Auftrag>> LadeAlleAsync() =>
        await kontext.Auftraege
            .Include(auftrag => auftrag.Kunde)
            .Include(auftrag => auftrag.Positionen)
                .ThenInclude(position => position.Artikel)
            .OrderBy(auftrag => auftrag.Auftragsnummer)
            .ToListAsync();

    public async Task FuegeHinzuAsync(Auftrag auftrag)
    {
        int? hoechste = await kontext.Auftraege
            .MaxAsync(vorhanden => (int?)vorhanden.Auftragsnummer);
        auftrag.WeiseNummerZu(hoechste + 1 ?? ErsteNummer);

        kontext.Auftraege.Add(auftrag);
        await kontext.SichereAsync();
    }
}
