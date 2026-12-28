using OrderFlow.Core;

namespace OrderFlow.Daten;

// Im Arbeitsspeicher gibt es nichts zu warten. Task.FromResult verpackt
// das fertige Ergebnis so, wie der Vertrag es verlangt.
public class ArtikelRepositoryImSpeicher : IArtikelRepository
{
    // Groß- und Kleinschreibung ist egal: "a-1001" findet "A-1001".
    readonly Dictionary<string, Artikel> artikelNachNummer =
        new(StringComparer.OrdinalIgnoreCase);

    public Task<IReadOnlyCollection<Artikel>> LadeAlleAsync() =>
        Task.FromResult<IReadOnlyCollection<Artikel>>(
            artikelNachNummer.Values);

    public Task<Artikel?> FindeAsync(string artikelnummer) =>
        Task.FromResult(
            artikelNachNummer.GetValueOrDefault(artikelnummer));

    public Task<bool> VersucheHinzufuegenAsync(Artikel artikel) =>
        Task.FromResult(
            artikelNachNummer.TryAdd(artikel.Artikelnummer, artikel));

    // Nichts zu tun: Im Wörterbuch liegt ein Verweis auf genau dieses
    // Objekt, die Änderung ist also schon da.
    public Task AktualisiereAsync(Artikel artikel) => Task.CompletedTask;
}
