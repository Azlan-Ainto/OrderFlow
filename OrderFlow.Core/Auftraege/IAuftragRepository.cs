namespace OrderFlow.Core;

public interface IAuftragRepository
{
    Task<IReadOnlyCollection<Auftrag>> LadeAlleAsync();

    // Liefert null, wenn es die Nummer nicht gibt.
    Task<Auftrag?> FindeAsync(int auftragsnummer);

    // Vergibt dabei die Auftragsnummer.
    Task FuegeHinzuAsync(Auftrag auftrag);

    Task AktualisiereAsync(Auftrag auftrag);
}
