namespace OrderFlow.Core;

public class Lager
{
    // Groß- und Kleinschreibung ist egal: "a-1001" findet "A-1001".
    readonly Dictionary<string, Artikel> artikelNachNummer =
        new(StringComparer.OrdinalIgnoreCase);

    // Nach außen nur zum Lesen. Hinzufügen geht allein über die
    // Methode, sonst könnte jemand die Prüfung umgehen.
    public IReadOnlyCollection<Artikel> AlleArtikel =>
        artikelNachNummer.Values;

    public bool VersucheHinzufuegen(Artikel artikel) =>
        artikelNachNummer.TryAdd(artikel.Artikelnummer, artikel);

    // Liefert null, wenn es die Nummer nicht gibt.
    public Artikel? Finde(string artikelnummer) =>
        artikelNachNummer.GetValueOrDefault(artikelnummer);
}
