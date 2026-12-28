using OrderFlow.Core;

namespace OrderFlow.Tests;

// Was hier steht, muss jedes Kunden-Repository leisten, egal wo es
// speichert. Die abgeleiteten Klassen erben alle Tests.
public abstract class KundenRepositoryVertrag
{
    protected abstract IKundenRepository Erstelle();

    [Fact]
    public async Task Nummern_beginnen_bei_10001_und_sind_fortlaufend()
    {
        IKundenRepository kunden = Erstelle();
        Kunde erster = Testdaten.NeuerKunde();
        Kunde zweiter = Testdaten.NeuerKunde();

        await kunden.FuegeHinzuAsync(erster);
        await kunden.FuegeHinzuAsync(zweiter);

        Assert.Equal(10001, erster.Kundennummer);
        Assert.Equal(10002, zweiter.Kundennummer);
    }

    [Fact]
    public async Task Ein_Kunde_laesst_sich_ueber_seine_Nummer_finden()
    {
        IKundenRepository kunden = Erstelle();
        Kunde kunde = Testdaten.NeuerKunde("Bäckerei Yilmaz");
        await kunden.FuegeHinzuAsync(kunde);

        Kunde? gefunden = await kunden.FindeAsync(kunde.Kundennummer);

        Assert.Equal("Bäckerei Yilmaz", gefunden?.Name);
    }

    [Fact]
    public async Task Eine_unbekannte_Nummer_liefert_null()
    {
        Assert.Null(await Erstelle().FindeAsync(4711));
    }

    [Theory]
    [InlineData("Berg", "Hausverwaltung Berg")]
    [InlineData("berg", "Hausverwaltung Berg")]
    [InlineData("essen", "Praxis O'Neill 100%")]
    [InlineData("O'Neill", "Praxis O'Neill 100%")]
    [InlineData("%", "Praxis O'Neill 100%")]
    public async Task Suche_findet_Name_und_Ort(
        string suchbegriff, string erwartet)
    {
        IKundenRepository kunden = await ErstelleMitZweiKundenAsync();

        Kunde kunde = Assert.Single(await kunden.SucheAsync(suchbegriff));

        Assert.Equal(erwartet, kunde.Name);
    }

    [Theory]
    [InlineData("Meier")]
    [InlineData("x' OR 1=1 --")]
    public async Task Suche_ohne_Treffer_bleibt_leer(string suchbegriff)
    {
        IKundenRepository kunden = await ErstelleMitZweiKundenAsync();

        Assert.Empty(await kunden.SucheAsync(suchbegriff));
    }

    async Task<IKundenRepository> ErstelleMitZweiKundenAsync()
    {
        IKundenRepository kunden = Erstelle();
        await kunden.FuegeHinzuAsync(new("Hausverwaltung Berg",
            new("Testweg 1", "00000", "Hagen")));
        await kunden.FuegeHinzuAsync(new("Praxis O'Neill 100%",
            new("Testweg 2", "00000", "Essen")));
        return kunden;
    }
}
