namespace OrderFlow.Core;

public interface IKundenRepository
{
    Task<IReadOnlyCollection<Kunde>> LadeAlleAsync();

    // Liefert null, wenn es die Nummer nicht gibt.
    Task<Kunde?> FindeAsync(int kundennummer);

    // Sucht in Name und Ort, Groß- und Kleinschreibung sind egal.
    Task<IReadOnlyCollection<Kunde>> SucheAsync(string suchbegriff);

    // Vergibt dabei die Kundennummer.
    Task FuegeHinzuAsync(Kunde kunde);

    Task AktualisiereAsync(Kunde kunde);
}
