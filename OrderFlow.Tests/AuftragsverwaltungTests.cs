using Microsoft.Extensions.Logging.Abstractions;
using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

public class AuftragsverwaltungTests
{
    readonly KundenRepositoryImSpeicher kunden = new();
    readonly AuftragRepositoryImSpeicher auftraege = new();
    readonly Auftragsverwaltung verwaltung;

    // xUnit baut für jeden Test ein neues Objekt dieser Klasse. Kein
    // Test sieht deshalb, was ein anderer hinterlassen hat.
    public AuftragsverwaltungTests()
    {
        FesteUhr uhr = new(new(2027, 1, 15, 8, 0, 0, TimeSpan.Zero));
        verwaltung = new(auftraege, kunden,
            new ArtikelRepositoryImSpeicher(), uhr,
            NullLogger<Auftragsverwaltung>.Instance);
    }

    [Fact]
    public async Task Ein_neuer_Auftrag_traegt_das_Datum_von_heute()
    {
        Auftrag auftrag = verwaltung.Beginne(
            await NeuerKundeAsync());

        Assert.Equal(new DateOnly(2027, 1, 15), auftrag.Datum);
    }

    [Fact]
    public async Task Annehmen_vergibt_eine_Nummer_und_zaehlt_mit()
    {
        Kunde kunde = await NeuerKundeAsync();
        Auftrag auftrag = verwaltung.Beginne(kunde);
        auftrag.FuegeHinzu(Testdaten.NeuerArtikel(), 1);

        await verwaltung.NimmAnAsync(auftrag);

        Assert.Equal(1001, auftrag.Auftragsnummer);
        Assert.Equal(1, kunde.AnzahlAuftraege);
        Assert.Same(
            auftrag, Assert.Single(await auftraege.LadeAlleAsync()));
    }

    [Fact]
    public async Task Ein_leerer_Auftrag_wird_abgelehnt()
    {
        Auftrag auftrag = verwaltung.Beginne(
            await NeuerKundeAsync());

        await Assert.ThrowsAsync<GeschaeftsregelException>(
            () => verwaltung.NimmAnAsync(auftrag));

        Assert.Empty(await auftraege.LadeAlleAsync());
    }

    [Fact]
    public async Task Stornieren_zaehlt_zurueck_und_merkt_sich_den_Tag()
    {
        Kunde kunde = await NeuerKundeAsync();
        Auftrag auftrag = verwaltung.Beginne(kunde);
        auftrag.FuegeHinzu(Testdaten.NeuerArtikel(), 1);
        await verwaltung.NimmAnAsync(auftrag);

        await verwaltung.StorniereAsync(auftrag.Auftragsnummer);

        Assert.Equal(0, kunde.AnzahlAuftraege);
        Assert.Equal(new DateOnly(2027, 1, 15), auftrag.StorniertAm);
    }

    [Fact]
    public async Task Ein_unbekannter_Auftrag_wird_gemeldet()
    {
        await Assert.ThrowsAsync<GeschaeftsregelException>(
            () => verwaltung.StorniereAsync(4711));
    }

    async Task<Kunde> NeuerKundeAsync()
    {
        Kunde kunde = Testdaten.NeuerKunde();
        await kunden.FuegeHinzuAsync(kunde);
        return kunde;
    }
}
