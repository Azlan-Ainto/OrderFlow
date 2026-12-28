using OrderFlow.Core;

namespace OrderFlow.Tests;

// Was hier steht, muss jedes Kunden-Repository leisten, egal wo es
// speichert. Die abgeleiteten Klassen erben alle Tests.
public abstract class KundenRepositoryVertrag
{
    protected abstract IKundenRepository Erstelle();

    [Fact]
    public void Nummern_beginnen_bei_10001_und_sind_fortlaufend()
    {
        IKundenRepository kunden = Erstelle();
        Kunde erster = Testdaten.NeuerKunde();
        Kunde zweiter = Testdaten.NeuerKunde();

        kunden.FuegeHinzu(erster);
        kunden.FuegeHinzu(zweiter);

        Assert.Equal(10001, erster.Kundennummer);
        Assert.Equal(10002, zweiter.Kundennummer);
    }

    [Fact]
    public void Ein_Kunde_laesst_sich_ueber_seine_Nummer_finden()
    {
        IKundenRepository kunden = Erstelle();
        Kunde kunde = Testdaten.NeuerKunde("Bäckerei Yilmaz");
        kunden.FuegeHinzu(kunde);

        Kunde? gefunden = kunden.Finde(kunde.Kundennummer);

        Assert.Equal("Bäckerei Yilmaz", gefunden?.Name);
    }

    [Fact]
    public void Eine_unbekannte_Nummer_liefert_null()
    {
        Assert.Null(Erstelle().Finde(4711));
    }
}
