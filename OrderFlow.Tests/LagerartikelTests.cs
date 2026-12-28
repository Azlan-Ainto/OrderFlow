using OrderFlow.Core;

namespace OrderFlow.Tests;

public class LagerartikelTests
{
    [Fact]
    public void Entnahme_verringert_den_Bestand()
    {
        Lagerartikel artikel = Testdaten.NeuerArtikel(bestand: 8);

        artikel.Entnehme(3);

        Assert.Equal(5, artikel.Bestand);
    }

    [Fact]
    public void Der_ganze_Bestand_darf_entnommen_werden()
    {
        Lagerartikel artikel = Testdaten.NeuerArtikel(bestand: 8);

        artikel.Entnehme(8);

        Assert.Equal(0, artikel.Bestand);
    }

    [Fact]
    public void Zu_grosse_Entnahme_wird_abgelehnt()
    {
        Lagerartikel artikel = Testdaten.NeuerArtikel(bestand: 8);

        var fehler = Assert.Throws<BestandNichtAusreichendException>(
            () => artikel.Entnehme(9));

        Assert.Equal(9, fehler.Angefordert);
        Assert.Equal(8, artikel.Bestand);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Entnahme_muss_groesser_als_null_sein(int menge)
    {
        Lagerartikel artikel = Testdaten.NeuerArtikel(bestand: 8);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => artikel.Entnehme(menge));
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(9, true)]
    [InlineData(10, false)]
    public void Unter_zehn_Stueck_ist_knapp(int bestand, bool erwartet)
    {
        Lagerartikel artikel = Testdaten.NeuerArtikel(bestand: bestand);

        Assert.Equal(erwartet, artikel.IstKnapp);
    }
}
