using OrderFlow.Core;

namespace OrderFlow.Daten;

public class AuftragRepositoryImSpeicher : IAuftragRepository
{
    const int ErsteNummer = 1001;

    readonly List<Auftrag> auftraege = [];

    public Task<IReadOnlyCollection<Auftrag>> LadeAlleAsync() =>
        Task.FromResult<IReadOnlyCollection<Auftrag>>(auftraege);

    public Task FuegeHinzuAsync(Auftrag auftrag)
    {
        auftrag.WeiseNummerZu(ErsteNummer + auftraege.Count);
        auftraege.Add(auftrag);
        return Task.CompletedTask;
    }
}
