using OrderFlow.Core;

namespace OrderFlow.Daten;

public class KundenRepositoryImSpeicher : IKundenRepository
{
    const int ErsteNummer = 10001;

    readonly Dictionary<int, Kunde> kundenNachNummer = [];

    public IReadOnlyCollection<Kunde> LadeAlle() =>
        kundenNachNummer.Values;

    public Kunde? Finde(int kundennummer) =>
        kundenNachNummer.GetValueOrDefault(kundennummer);

    public void FuegeHinzu(Kunde kunde)
    {
        kunde.WeiseNummerZu(ErsteNummer + kundenNachNummer.Count);
        kundenNachNummer.Add(kunde.Kundennummer, kunde);
    }

    // Nichts zu tun: Im Wörterbuch liegt ein Verweis auf genau dieses
    // Objekt, die Änderung ist also schon da.
    public void Aktualisiere(Kunde kunde)
    {
    }
}
