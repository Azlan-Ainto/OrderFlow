using Microsoft.Extensions.Logging;

namespace OrderFlow.Core;

// Hier steht, was im Betrieb passiert, wenn ein Auftrag angenommen
// wird. Woher die Daten kommen und wohin sie gehen, wissen allein die
// Repositorys.
public class Auftragsverwaltung(
    IAuftragRepository auftraege,
    IKundenRepository kunden,
    IArtikelRepository sortiment,
    TimeProvider uhr,
    ILogger<Auftragsverwaltung> protokoll)
{
    public Task<IReadOnlyCollection<Auftrag>> LadeAlleAsync() =>
        auftraege.LadeAlleAsync();

    public Auftrag Beginne(Kunde kunde) =>
        new(kunde, DateOnly.FromDateTime(uhr.GetLocalNow().DateTime));

    public async Task NimmAnAsync(Auftrag auftrag)
    {
        if (auftrag.Positionen.Count == 0)
        {
            throw new GeschaeftsregelException(
                "Ein Auftrag braucht mindestens eine Position.");
        }

        // Erst alles ändern, dann speichern: So landet der Auftrag mit
        // dem Zähler und den Beständen in derselben Transaktion.
        auftrag.Kunde.VermerkeAuftrag();
        await auftraege.FuegeHinzuAsync(auftrag);
        await kunden.AktualisiereAsync(auftrag.Kunde);

        // Das Entnehmen hat die Bestände verändert.
        foreach (Auftragsposition position in auftrag.Positionen)
        {
            await sortiment.AktualisiereAsync(position.Artikel);
        }

        protokoll.LogInformation(
            "Auftrag {Auftragsnummer} für Kunde {Kundennummer} angenommen",
            auftrag.Auftragsnummer, auftrag.Kunde.Kundennummer);
    }
}
