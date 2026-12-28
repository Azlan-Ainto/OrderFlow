using Microsoft.Extensions.Logging;

namespace OrderFlow.Core;

// Hier steht, was im Betrieb passiert, wenn ein Auftrag angenommen
// oder storniert wird. Woher die Daten kommen und wohin sie gehen, wissen allein die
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
        new(kunde, Heute);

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
        await AktualisiereKundeUndArtikelAsync(auftrag);

        protokoll.LogInformation(
            "Auftrag {Auftragsnummer} für Kunde {Kundennummer} angenommen",
            auftrag.Auftragsnummer, auftrag.Kunde.Kundennummer);
    }

    public async Task<Auftrag> StorniereAsync(int auftragsnummer)
    {
        Auftrag auftrag = await auftraege.FindeAsync(auftragsnummer)
            ?? throw new GeschaeftsregelException(
                $"Auftrag {auftragsnummer} ist nicht bekannt.");

        // Wie beim Annehmen: erst alles ändern, dann speichern.
        auftrag.Storniere(Heute);
        auftrag.Kunde.VermerkeStorno();
        await auftraege.AktualisiereAsync(auftrag);
        await AktualisiereKundeUndArtikelAsync(auftrag);

        protokoll.LogInformation(
            "Auftrag {Auftragsnummer} storniert", auftragsnummer);
        return auftrag;
    }

    // Annehmen und Stornieren ändern den Zähler und die Bestände.
    async Task AktualisiereKundeUndArtikelAsync(Auftrag auftrag)
    {
        await kunden.AktualisiereAsync(auftrag.Kunde);
        foreach (Auftragsposition position in auftrag.Positionen)
        {
            await sortiment.AktualisiereAsync(position.Artikel);
        }
    }

    DateOnly Heute =>
        DateOnly.FromDateTime(uhr.GetLocalNow().DateTime);
}
