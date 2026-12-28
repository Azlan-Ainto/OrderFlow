namespace OrderFlow.Core;

public interface IArtikelRepository
{
    IReadOnlyCollection<Artikel> LadeAlle();

    // Liefert null, wenn es die Nummer nicht gibt.
    Artikel? Finde(string artikelnummer);

    // Liefert false, wenn die Nummer schon vergeben ist.
    bool VersucheHinzufuegen(Artikel artikel);

    void Aktualisiere(Artikel artikel);
}
