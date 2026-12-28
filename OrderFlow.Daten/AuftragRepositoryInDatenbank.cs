using Microsoft.EntityFrameworkCore;
using OrderFlow.Core;

namespace OrderFlow.Daten;

public class AuftragRepositoryInDatenbank(OrderFlowKontext kontext)
    : IAuftragRepository
{
    const int ErsteNummer = 1001;

    public IReadOnlyCollection<Auftrag> LadeAlle() =>
        kontext.Auftraege
            .Include(auftrag => auftrag.Kunde)
            .Include(auftrag => auftrag.Positionen)
                .ThenInclude(position => position.Artikel)
            .OrderBy(auftrag => auftrag.Auftragsnummer)
            .ToList();

    public void FuegeHinzu(Auftrag auftrag)
    {
        int? hoechste = kontext.Auftraege
            .Max(vorhanden => (int?)vorhanden.Auftragsnummer);
        auftrag.WeiseNummerZu(hoechste + 1 ?? ErsteNummer);

        kontext.Auftraege.Add(auftrag);
        kontext.Sichere();
    }
}
