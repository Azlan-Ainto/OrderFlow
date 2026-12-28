using Microsoft.Extensions.Logging.Abstractions;
using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

// Ein Konstruktor kann nicht warten. Für asynchrone Vorbereitungen gibt
// es in xUnit deshalb IAsyncLifetime.
public class AuftragInDatenbankTests : IAsyncLifetime
{
    readonly Testdatenbank datenbank = new();

    public async Task InitializeAsync()
    {
        await using OrderFlowKontext kontext = datenbank.NeuerKontext();
        await new KundenRepositoryInDatenbank(kontext)
            .FuegeHinzuAsync(Testdaten.NeuerKunde());
        await new ArtikelRepositoryInDatenbank(kontext)
            .VersucheHinzufuegenAsync(Testdaten.NeuerArtikel(
                "A-1", preis: 4.99m, bestand: 100));
    }

    [Fact]
    public async Task Auftrag_Zaehler_und_Bestand_gemeinsam_gespeichert()
    {
        await using (OrderFlowKontext kontext = datenbank.NeuerKontext())
        {
            Auftrag auftrag = await BeginneAuftragAsync(kontext, menge: 50);
            await NeueVerwaltung(kontext).NimmAnAsync(auftrag);
        }

        await using OrderFlowKontext danach = datenbank.NeuerKontext();
        Auftrag geladen = Assert.Single(
            await new AuftragRepositoryInDatenbank(danach)
                .LadeAlleAsync());
        Auftragsposition position = Assert.Single(geladen.Positionen);

        Assert.Equal(1001, geladen.Auftragsnummer);
        Assert.Equal(1, geladen.Kunde.AnzahlAuftraege);
        Assert.Equal(4.99m, position.Einzelpreis);
        Assert.Equal(0.05m, position.Rabattsatz);
        Assert.Equal(50, (await LadeArtikelAsync(danach)).Bestand);
    }

    [Fact]
    public async Task Ein_abgebrochener_Auftrag_hinterlaesst_keine_Spuren()
    {
        await using (OrderFlowKontext kontext = datenbank.NeuerKontext())
        {
            await BeginneAuftragAsync(kontext, menge: 50);
        }

        await using OrderFlowKontext danach = datenbank.NeuerKontext();
        Assert.Equal(100, (await LadeArtikelAsync(danach)).Bestand);
    }

    [Fact]
    public async Task Zwei_Plaetze_ueberschreiben_sich_nicht_gegenseitig()
    {
        await using OrderFlowKontext buero = datenbank.NeuerKontext();
        await using OrderFlowKontext lager = datenbank.NeuerKontext();
        Lagerartikel imBuero = await LadeArtikelAsync(buero);
        Lagerartikel imLager = await LadeArtikelAsync(lager);

        imBuero.Entnehme(60);
        await buero.SichereAsync();
        imLager.Entnehme(60);

        await Assert.ThrowsAsync<GeschaeftsregelException>(
            lager.SichereAsync);
    }

    [Fact]
    public async Task Ein_Storno_bleibt_und_gibt_die_Nummer_nicht_frei()
    {
        await NimmAnAsync(menge: 50);
        await using (OrderFlowKontext kontext = datenbank.NeuerKontext())
        {
            await NeueVerwaltung(kontext).StorniereAsync(1001);
        }

        await NimmAnAsync(menge: 1);

        await using OrderFlowKontext danach = datenbank.NeuerKontext();
        IReadOnlyCollection<Auftrag> alle =
            await new AuftragRepositoryInDatenbank(danach)
                .LadeAlleAsync();
        Assert.Equal([1001, 1002],
            alle.Select(auftrag => auftrag.Auftragsnummer));
        Assert.True(alle.First().IstStorniert);
        Assert.Equal(1, alle.First().Kunde.AnzahlAuftraege);
        Assert.Equal(99, (await LadeArtikelAsync(danach)).Bestand);
    }

    [Fact]
    public async Task Zwei_Plaetze_stornieren_nicht_denselben_Auftrag()
    {
        await NimmAnAsync(menge: 50);
        await using OrderFlowKontext buero = datenbank.NeuerKontext();
        await using OrderFlowKontext lager = datenbank.NeuerKontext();

        // Beide haben den Auftrag schon auf dem Bildschirm. Dass die
        // Ware nicht zweimal zurückkommt, liegt am geprüften Bestand.
        await new AuftragRepositoryInDatenbank(lager).FindeAsync(1001);
        await NeueVerwaltung(buero).StorniereAsync(1001);

        await Assert.ThrowsAsync<GeschaeftsregelException>(
            () => NeueVerwaltung(lager).StorniereAsync(1001));
    }

    async Task NimmAnAsync(int menge)
    {
        await using OrderFlowKontext kontext = datenbank.NeuerKontext();
        await NeueVerwaltung(kontext).NimmAnAsync(
            await BeginneAuftragAsync(kontext, menge));
    }

    static async Task<Lagerartikel> LadeArtikelAsync(
        OrderFlowKontext kontext) =>
        (Lagerartikel)(await new ArtikelRepositoryInDatenbank(kontext)
            .FindeAsync("A-1"))!;

    static async Task<Auftrag> BeginneAuftragAsync(
        OrderFlowKontext kontext, int menge)
    {
        Kunde? kunde = await new KundenRepositoryInDatenbank(kontext)
            .FindeAsync(10001);
        Auftrag auftrag = NeueVerwaltung(kontext).Beginne(kunde!);
        auftrag.FuegeHinzu(await LadeArtikelAsync(kontext), menge);
        return auftrag;
    }

    static Auftragsverwaltung NeueVerwaltung(OrderFlowKontext kontext) =>
        new(new AuftragRepositoryInDatenbank(kontext),
            new KundenRepositoryInDatenbank(kontext),
            new ArtikelRepositoryInDatenbank(kontext),
            TimeProvider.System,
            NullLogger<Auftragsverwaltung>.Instance);

    public Task DisposeAsync()
    {
        datenbank.Dispose();
        return Task.CompletedTask;
    }
}
