namespace OrderFlow.Core;

public interface IArtikelRepository
{
    Task<IReadOnlyCollection<Artikel>> LadeAlleAsync();

    // Liefert null, wenn es die Nummer nicht gibt.
    Task<Artikel?> FindeAsync(string artikelnummer);

    // Liefert false, wenn die Nummer schon vergeben ist.
    Task<bool> VersucheHinzufuegenAsync(Artikel artikel);

    Task AktualisiereAsync(Artikel artikel);
}
