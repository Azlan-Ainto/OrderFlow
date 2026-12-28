using OrderFlow.Core;

namespace OrderFlow.Daten;

public class KundenRepositoryImSpeicher : IKundenRepository
{
    const int ErsteNummer = 10001;

    readonly Dictionary<int, Kunde> kundenNachNummer = [];

    public Task<IReadOnlyCollection<Kunde>> LadeAlleAsync() =>
        Task.FromResult<IReadOnlyCollection<Kunde>>(
            kundenNachNummer.Values);

    public Task<Kunde?> FindeAsync(int kundennummer) =>
        Task.FromResult(kundenNachNummer.GetValueOrDefault(kundennummer));

    public Task<IReadOnlyCollection<Kunde>> SucheAsync(
        string suchbegriff) =>
        Task.FromResult<IReadOnlyCollection<Kunde>>(
            kundenNachNummer.Values
                .Where(kunde => Enthaelt(kunde.Name, suchbegriff)
                    || Enthaelt(kunde.Adresse.Ort, suchbegriff))
                .OrderBy(kunde => kunde.Name)
                .ToList());

    public Task FuegeHinzuAsync(Kunde kunde)
    {
        kunde.WeiseNummerZu(ErsteNummer + kundenNachNummer.Count);
        kundenNachNummer.Add(kunde.Kundennummer, kunde);
        return Task.CompletedTask;
    }

    // Nichts zu tun: Im Wörterbuch liegt ein Verweis auf genau dieses
    // Objekt, die Änderung ist also schon da.
    public Task AktualisiereAsync(Kunde kunde) => Task.CompletedTask;

    static bool Enthaelt(string text, string suchbegriff) =>
        text.Contains(
            suchbegriff, StringComparison.CurrentCultureIgnoreCase);
}
