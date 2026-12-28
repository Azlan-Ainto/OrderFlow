namespace OrderFlow.Core;

public interface IKundenRepository
{
    IReadOnlyCollection<Kunde> LadeAlle();

    // Liefert null, wenn es die Nummer nicht gibt.
    Kunde? Finde(int kundennummer);

    // Vergibt dabei die Kundennummer.
    void FuegeHinzu(Kunde kunde);

    void Aktualisiere(Kunde kunde);
}
