using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

public abstract class ArtikelRepositoryVertrag
{
    protected abstract IArtikelRepository Erstelle();

    [Fact]
    public async Task Gross_und_Kleinschreibung_ist_egal()
    {
        IArtikelRepository sortiment = Erstelle();
        await sortiment.VersucheHinzufuegenAsync(
            Testdaten.NeuerArtikel("A-1001"));

        Artikel? gefunden = await sortiment.FindeAsync("a-1001");

        Assert.Equal("A-1001", gefunden?.Artikelnummer);
    }

    [Fact]
    public async Task Eine_vergebene_Nummer_wird_abgelehnt()
    {
        IArtikelRepository sortiment = Erstelle();
        Assert.True(await sortiment.VersucheHinzufuegenAsync(
            Testdaten.NeuerArtikel("A-1001")));

        Assert.False(await sortiment.VersucheHinzufuegenAsync(
            Testdaten.NeuerArtikel("a-1001")));

        Assert.Single(await sortiment.LadeAlleAsync());
    }
}

public class ArtikelRepositoryImSpeicherTests : ArtikelRepositoryVertrag
{
    protected override IArtikelRepository Erstelle() =>
        new ArtikelRepositoryImSpeicher();
}

public class ArtikelRepositoryInDatenbankTests
    : ArtikelRepositoryVertrag, IDisposable
{
    readonly Testdatenbank datenbank = new();

    protected override IArtikelRepository Erstelle() =>
        new ArtikelRepositoryInDatenbank(datenbank.NeuerKontext());

    public void Dispose() => datenbank.Dispose();
}
