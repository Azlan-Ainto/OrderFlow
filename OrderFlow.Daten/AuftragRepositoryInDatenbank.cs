using Microsoft.EntityFrameworkCore;
using OrderFlow.Core;

namespace OrderFlow.Daten;

public class AuftragRepositoryInDatenbank(OrderFlowKontext kontext)
    : IAuftragRepository
{
    const int ErsteNummer = 1001;

    public async Task<IReadOnlyCollection<Auftrag>> LadeAlleAsync() =>
        await Vollstaendig()
            .OrderBy(auftrag => auftrag.Auftragsnummer)
            .ToListAsync();

    public Task<Auftrag?> FindeAsync(int auftragsnummer) =>
        Vollstaendig().SingleOrDefaultAsync(
            auftrag => auftrag.Auftragsnummer == auftragsnummer);

    public async Task FuegeHinzuAsync(Auftrag auftrag)
    {
        int? hoechste = await kontext.Auftraege
            .MaxAsync(vorhanden => (int?)vorhanden.Auftragsnummer);
        auftrag.WeiseNummerZu(hoechste + 1 ?? ErsteNummer);

        kontext.Auftraege.Add(auftrag);
        await kontext.SichereAsync();
    }

    public Task AktualisiereAsync(Auftrag auftrag) =>
        kontext.SichereAsync();

    // Ein Auftrag ohne Kunde und Positionen wäre unbrauchbar. Deshalb
    // laden alle Abfragen beides mit.
    IQueryable<Auftrag> Vollstaendig() =>
        kontext.Auftraege
            .Include(auftrag => auftrag.Kunde)
            .Include(auftrag => auftrag.Positionen)
                .ThenInclude(position => position.Artikel);
}
