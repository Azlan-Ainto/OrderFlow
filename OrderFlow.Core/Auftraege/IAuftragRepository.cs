namespace OrderFlow.Core;

public interface IAuftragRepository
{
    IReadOnlyCollection<Auftrag> LadeAlle();

    // Vergibt dabei die Auftragsnummer.
    void FuegeHinzu(Auftrag auftrag);
}
