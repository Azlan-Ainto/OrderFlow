namespace OrderFlow.Core;

public class Kundenkartei
{
    readonly Dictionary<int, Kunde> kundenNachNummer = [];

    public IReadOnlyCollection<Kunde> AlleKunden =>
        kundenNachNummer.Values;

    public void FuegeHinzu(Kunde kunde) =>
        kundenNachNummer.Add(kunde.Kundennummer, kunde);

    public Kunde? Finde(int kundennummer) =>
        kundenNachNummer.GetValueOrDefault(kundennummer);
}
