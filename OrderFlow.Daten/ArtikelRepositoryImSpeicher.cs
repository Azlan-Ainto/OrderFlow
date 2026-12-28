using OrderFlow.Core;

namespace OrderFlow.Daten;

public class ArtikelRepositoryImSpeicher : IArtikelRepository
{
    // Groß- und Kleinschreibung ist egal: "a-1001" findet "A-1001".
    readonly Dictionary<string, Artikel> artikelNachNummer =
        new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<Artikel> LadeAlle() =>
        artikelNachNummer.Values;

    public Artikel? Finde(string artikelnummer) =>
        artikelNachNummer.GetValueOrDefault(artikelnummer);

    public bool VersucheHinzufuegen(Artikel artikel) =>
        artikelNachNummer.TryAdd(artikel.Artikelnummer, artikel);

    // Nichts zu tun: Im Wörterbuch liegt ein Verweis auf genau dieses
    // Objekt, die Änderung ist also schon da.
    public void Aktualisiere(Artikel artikel)
    {
    }
}
