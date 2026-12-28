using Microsoft.EntityFrameworkCore;
using OrderFlow.Core;

namespace OrderFlow.Daten;

public class ArtikelRepositoryInDatenbank(OrderFlowKontext kontext)
    : IArtikelRepository
{
    public async Task<IReadOnlyCollection<Artikel>> LadeAlleAsync() =>
        await kontext.Artikel
            .OrderBy(artikel => artikel.Artikelnummer)
            .ToListAsync();

    public Task<Artikel?> FindeAsync(string artikelnummer) =>
        kontext.Artikel.SingleOrDefaultAsync(
            artikel => artikel.Artikelnummer == artikelnummer);

    public async Task<bool> VersucheHinzufuegenAsync(Artikel artikel)
    {
        if (await FindeAsync(artikel.Artikelnummer) is not null)
        {
            return false;
        }

        kontext.Artikel.Add(artikel);
        await kontext.SichereAsync();
        return true;
    }

    public Task AktualisiereAsync(Artikel artikel) =>
        kontext.SichereAsync();
}
