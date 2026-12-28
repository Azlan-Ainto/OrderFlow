using OrderFlow.Core;

namespace OrderFlow.Daten;

public class AuftragRepositoryImSpeicher : IAuftragRepository
{
    const int ErsteNummer = 1001;

    readonly List<Auftrag> auftraege = [];

    public IReadOnlyCollection<Auftrag> LadeAlle() => auftraege;

    public void FuegeHinzu(Auftrag auftrag)
    {
        auftrag.WeiseNummerZu(ErsteNummer + auftraege.Count);
        auftraege.Add(auftrag);
    }
}
