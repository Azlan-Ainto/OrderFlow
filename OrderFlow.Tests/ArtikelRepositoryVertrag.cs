using OrderFlow.Core;
using OrderFlow.Daten;

namespace OrderFlow.Tests;

public abstract class ArtikelRepositoryVertrag
{
    protected abstract IArtikelRepository Erstelle();

    [Fact]
    public void Gross_und_Kleinschreibung_ist_egal()
    {
        IArtikelRepository sortiment = Erstelle();
        sortiment.VersucheHinzufuegen(Testdaten.NeuerArtikel("A-1001"));

        Assert.Equal("A-1001", sortiment.Finde("a-1001")?.Artikelnummer);
    }

    [Fact]
    public void Eine_vergebene_Nummer_wird_abgelehnt()
    {
        IArtikelRepository sortiment = Erstelle();
        Assert.True(sortiment.VersucheHinzufuegen(
            Testdaten.NeuerArtikel("A-1001")));

        Assert.False(sortiment.VersucheHinzufuegen(
            Testdaten.NeuerArtikel("a-1001")));

        Assert.Single(sortiment.LadeAlle());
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
