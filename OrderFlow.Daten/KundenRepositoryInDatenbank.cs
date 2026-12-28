using OrderFlow.Core;

namespace OrderFlow.Daten;

public class KundenRepositoryInDatenbank(OrderFlowKontext kontext)
    : IKundenRepository
{
    const int ErsteNummer = 10001;

    public IReadOnlyCollection<Kunde> LadeAlle() =>
        kontext.Kunden
            .OrderBy(kunde => kunde.Kundennummer)
            .ToList();

    public Kunde? Finde(int kundennummer) =>
        kontext.Kunden.SingleOrDefault(
            kunde => kunde.Kundennummer == kundennummer);

    public void FuegeHinzu(Kunde kunde)
    {
        // Das Fragezeichen macht aus einer leeren Tabelle ein null
        // statt einer Ausnahme.
        int? hoechste = kontext.Kunden
            .Max(vorhanden => (int?)vorhanden.Kundennummer);
        kunde.WeiseNummerZu(hoechste + 1 ?? ErsteNummer);

        kontext.Kunden.Add(kunde);
        kontext.Sichere();
    }

    // Der Kontext hat sich gemerkt, was sich am Kunden geändert hat.
    public void Aktualisiere(Kunde kunde) => kontext.Sichere();
}
