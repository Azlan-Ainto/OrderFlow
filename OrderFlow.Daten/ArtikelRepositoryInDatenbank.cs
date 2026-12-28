using OrderFlow.Core;

namespace OrderFlow.Daten;

public class ArtikelRepositoryInDatenbank(OrderFlowKontext kontext)
    : IArtikelRepository
{
    public IReadOnlyCollection<Artikel> LadeAlle() =>
        kontext.Artikel
            .OrderBy(artikel => artikel.Artikelnummer)
            .ToList();

    public Artikel? Finde(string artikelnummer) =>
        kontext.Artikel.SingleOrDefault(
            artikel => artikel.Artikelnummer == artikelnummer);

    public bool VersucheHinzufuegen(Artikel artikel)
    {
        if (Finde(artikel.Artikelnummer) is not null)
        {
            return false;
        }

        kontext.Artikel.Add(artikel);
        kontext.Sichere();
        return true;
    }

    public void Aktualisiere(Artikel artikel) => kontext.Sichere();
}
