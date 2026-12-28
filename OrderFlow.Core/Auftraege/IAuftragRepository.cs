namespace OrderFlow.Core;

public interface IAuftragRepository
{
    Task<IReadOnlyCollection<Auftrag>> LadeAlleAsync();

    // Vergibt dabei die Auftragsnummer.
    Task FuegeHinzuAsync(Auftrag auftrag);
}
